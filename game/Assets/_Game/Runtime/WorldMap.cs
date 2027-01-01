using System;
using System.Collections.Generic;
using UnityEngine;

namespace Wayc.Game
{
    /// <summary>The world on the TV: a pin for every airport and a line for every flight between them.</summary>
    public sealed class WorldMap : MonoBehaviour
    {
        public const float North = 84, South = -78.5f;
        private const int Steps = 48;
        private const float Reach = .45f;
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor"), EmissionColor = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private Vector2 size;
        [SerializeField] private Mesh pin;
        [SerializeField] private Material paint;
        [SerializeField] private MeshFilter travelled, latest;
        [SerializeField] private Transform plane;
        private readonly List<Renderer> pins = new List<Renderer>();
        private readonly List<Vector3> places = new List<Vector3>();
        private readonly List<bool> open = new List<bool>();
        private Vector3[] leg;
        private float flown, duration;
        private int chosen;
        private Action landed;

        /// <summary>Where a place is on the picture.</summary>
        public Vector3 Place(float latitude, float longitude) =>
            new Vector3(longitude / 360 * size.x, ((latitude - South) / (North - South) - .5f) * size.y, 0);

        /// <param name="airports">In the order of the journey.</param>
        /// <param name="isOpen">Which of them can be chosen.</param>
        /// <param name="flights">How many of the flights between them have been made.</param>
        public void Show(IReadOnlyList<AirportDefinition> airports, Func<int, bool> isOpen, int flights, int current)
        {
            while (pins.Count < airports.Count)
            {
                var made = new GameObject("Pin");
                made.transform.SetParent(transform, false);
                made.AddComponent<MeshFilter>().sharedMesh = pin;
                pins.Add(made.AddComponent<MeshRenderer>());
                pins[^1].sharedMaterial = paint;
            }
            places.Clear();
            open.Clear();
            chosen = current;
            for (int i = 0; i < airports.Count; i++)
            {
                places.Add(Place(airports[i].Latitude, airports[i].Longitude));
                open.Add(isOpen(i));
                pins[i].transform.localPosition = places[i] + Vector3.back * (i == current ? .05f : open[i] ? .03f : .02f);
                Paint(pins[i], i == current ? Palette.SafetyYellow : open[i] ? Palette.Paper : Palette.MachineTrim, open[i] ? .8f : .1f);
            }
            var lines = new List<Vector3[]>();
            for (int i = 0; i < flights - 1; i++) lines.Add(Flight(places[i], places[i + 1]));
            Draw(travelled, lines, .011f, 1);
            lines.Clear();
            leg = flights > 0 ? Flight(places[flights - 1], places[flights]) : null;
            if (leg != null) lines.Add(leg);
            Draw(latest, lines, .02f, 1);
            Paint(travelled.GetComponent<Renderer>(), Color.Lerp(Palette.TvPicture, Palette.Sky, .55f), .5f);
            Paint(latest.GetComponent<Renderer>(), Palette.SafetyYellow, .9f);
            duration = 0;
            landed = null;
            plane.gameObject.SetActive(leg != null);
            if (leg != null) Fly(1);
        }

        /// <summary>Makes the latest flight once more, from take-off.</summary>
        public void TakeOff(float seconds, Action whenLanded)
        {
            if (leg == null) { whenLanded?.Invoke(); return; }
            flown = 0;
            duration = seconds;
            landed = whenLanded;
            Fly(0);
        }

        /// <summary>The closest airport that can be chosen, or -1. Generous, because Europe is small.</summary>
        public int Nearest(Vector3 worldPoint)
        {
            Vector3 at = transform.InverseTransformPoint(worldPoint);
            int best = -1;
            float closest = Reach;
            for (int i = 0; i < places.Count; i++)
            {
                float distance = Vector2.Distance(at, places[i]);
                if (!open[i] || distance >= closest) continue;
                closest = distance;
                best = i;
            }
            return best;
        }

        private void Update()
        {
            for (int i = 0; i < places.Count; i++)
                pins[i].transform.localScale = Vector3.one * (i == chosen ? 1.5f + .2f * Mathf.Sin(Time.unscaledTime * 5) : open[i] ? 1 : .7f);
            if (duration <= 0) return;
            // Time stands still while the TV is on. Aircraft do not.
            flown = Mathf.Min(1, flown + Mathf.Min(Time.unscaledDeltaTime, .05f) / duration);
            Fly(Mathf.SmoothStep(0, 1, flown));
            if (flown < 1) return;
            duration = 0;
            Action done = landed;
            landed = null;
            done?.Invoke();
        }

        private void Fly(float part)
        {
            Draw(latest, new List<Vector3[]> { leg }, .02f, part);
            float at = part * (leg.Length - 1);
            int i = Mathf.Min((int)at, leg.Length - 2);
            Vector3 along = leg[i + 1] - leg[i];
            plane.localPosition = Wrap(Vector3.Lerp(leg[i], leg[i + 1], at - i)) + Vector3.back * .08f;
            plane.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(along.y, along.x) * Mathf.Rad2Deg);
        }

        /// <summary>A bow from one place to another, the short way round. It may leave the picture on one side and come in on the other.</summary>
        private Vector3[] Flight(Vector3 from, Vector3 to)
        {
            if (to.x - from.x > size.x / 2) to.x -= size.x;
            else if (from.x - to.x > size.x / 2) to.x += size.x;
            float bow = Mathf.Min(.55f, Vector3.Distance(from, to) * .16f);
            var path = new Vector3[Steps + 1];
            for (int i = 0; i <= Steps; i++)
            {
                float t = (float)i / Steps;
                path[i] = Vector3.Lerp(from, to, t) + Vector3.up * (4 * bow * t * (1 - t));
                path[i].y = Mathf.Min(path[i].y, size.y / 2 - .03f);
            }
            return path;
        }

        private Vector3 Wrap(Vector3 at)
        {
            at.x = Mathf.Repeat(at.x + size.x / 2, size.x) - size.x / 2;
            return at;
        }

        private void Draw(MeshFilter into, List<Vector3[]> paths, float width, float part)
        {
            var points = new List<Vector3>();
            var faces = new List<int>();
            foreach (Vector3[] path in paths)
                for (int i = 0; i < path.Length - 1; i++)
                {
                    float end = part * (path.Length - 1) - i;
                    if (end <= 0) break;
                    // Dashes, as on every map with an aircraft on it.
                    if (i % 3 == 2) continue;
                    Vector3 a = Wrap(path[i]), b = a + (path[i + 1] - path[i]) * Mathf.Min(1, end);
                    Vector3 aside = Vector3.Cross(b - a, Vector3.forward).normalized * width / 2;
                    int n = points.Count;
                    points.AddRange(new[] { a - aside, a + aside, b + aside, b - aside });
                    // Both ways round, so it does not matter which way the flight goes.
                    faces.AddRange(new[] { n, n + 1, n + 2, n, n + 2, n + 3, n, n + 2, n + 1, n, n + 3, n + 2 });
                }
            if (into.sharedMesh == null || !into.sharedMesh.name.StartsWith("Flights")) into.sharedMesh = new Mesh { name = "Flights" };
            Mesh mesh = into.sharedMesh;
            mesh.Clear();
            mesh.SetVertices(points);
            mesh.SetTriangles(faces, 0);
            mesh.SetNormals(points.ConvertAll(_ => Vector3.back));
            mesh.RecalculateBounds();
        }

        private void OnDestroy()
        {
            Destroy(travelled.sharedMesh);
            Destroy(latest.sharedMesh);
        }

        private static void Paint(Renderer part, Color colour, float glow)
        {
            var look = new MaterialPropertyBlock();
            look.SetColor(BaseColor, colour);
            look.SetColor(EmissionColor, colour.linear * glow);
            part.SetPropertyBlock(look);
        }
    }
}
