using UnityEngine;
using Wayc.Rules;
using static Wayc.Game.Shapes;

namespace Wayc.Game
{
    /// <summary>Eyes, brows and a mouth that show how somebody feels about airport security.</summary>
    public sealed class Face
    {
        private const int MouthPoints = 15;
        private readonly Appearance look;
        private readonly HeadShape shape;
        private readonly Transform[] pupils = new Transform[2], upperLids = new Transform[2], lowerLids = new Transform[2], brows = new Transform[2];
        private readonly Vector3[] browHomes = new Vector3[2];
        private readonly Mesh lips, inside;
        private readonly Vector3[] lipVertices = new Vector3[MouthPoints * 4], insideVertices = new Vector3[MouthPoints * 2];
        private readonly Material skin;
        private readonly Color skinColour;
        private readonly float mouthOut;
        private float nextBlink = 2, blink;

        public Face(Transform head, Appearance look, HeadShape shape, FigureParts parts, Material skin)
        {
            this.look = look;
            this.shape = shape;
            this.skin = skin;
            skinColour = Palette.Skin(look);
            Color hair = Palette.HairColours[look.hair];
            float radius = .27f * look.eyeSize;
            for (int i = 0; i < 2; i++)
            {
                int side = i == 0 ? -1 : 1;
                Vector3 surface = shape.Point(.1f, side * .4f * look.eyeSpacing);
                Transform eye = parts.Pivot(head, surface + new Vector3(0, 0, radius * .45f));
                parts.Add(eye, Capsule(radius, radius * 2, 22), Vector3.zero, Palette.Paper, .8f);
                pupils[i] = parts.Pivot(eye, Vector3.zero);
                parts.Add(pupils[i], Cylinder(radius * .52f, .04f, 22), new Vector3(0, 0, -radius * .9f), Palette.EyeColours[look.eyes], .8f, new Vector3(90, 0, 0));
                parts.Add(pupils[i], Cylinder(radius * .27f, .04f, 18), new Vector3(0, 0, -radius * .95f), Palette.Shadow, .9f, new Vector3(90, 0, 0));
                upperLids[i] = parts.Pivot(eye, Vector3.zero);
                parts.Add(upperLids[i], Dome(radius * 1.12f), Vector3.zero, skin);
                if (look.lashes > 1.1f)
                {
                    // Along the edge of the lid, thicker and further out towards the temple.
                    var path = new Vector3[11];
                    var thick = new float[path.Length];
                    for (int k = 0; k < path.Length; k++)
                    {
                        float along = (float)k / (path.Length - 1), turn = Mathf.Lerp(-1.1f, 1.35f, along) * side, tip = Mathf.Max(0, along - .72f) / .28f;
                        path[k] = new Vector3(Mathf.Sin(turn), tip * .22f, -Mathf.Cos(turn)) * (radius * (1.13f + tip * .28f));
                        thick[k] = radius * .15f * look.lashes * Mathf.Sin(Mathf.PI * Mathf.Lerp(.12f, .95f, along));
                    }
                    parts.Add(upperLids[i], Tube(path, thick, 8), Vector3.zero, Palette.Shadow, .2f);
                }
                lowerLids[i] = parts.Pivot(eye, Vector3.zero);
                parts.Add(lowerLids[i], Dome(radius * 1.1f), Vector3.zero, skin, new Vector3(180, 0, 0));

                browHomes[i] = shape.Point(.1f, side * .4f * look.eyeSpacing, .06f) + new Vector3(0, radius + .2f, .06f);
                brows[i] = parts.Pivot(head, browHomes[i]);
                parts.Add(brows[i], RoundedBox(.66f, .11f * look.browThickness + .03f, .16f, .07f), Vector3.zero,
                    look.hair == 7 ? Palette.HairColours[6] : hair, .1f);
            }

            float noseLength = .44f * look.noseLength + .12f;
            GameObject nose = parts.Add(head, Capsule(.2f, noseLength + .25f), shape.Front(0, -.14f, .08f), skin, new Vector3(-14, 0, 0));
            nose.transform.localScale = new Vector3(.75f * look.noseWidth + .25f, 1, 1.15f);
            parts.Add(head, Capsule(.17f, .34f), shape.Front(0, -.14f - noseLength * .38f, .14f), skin).transform.localScale = new Vector3(look.noseWidth * .9f + .35f, .85f, 1.05f);

            bool hairy = look.beard >= BeardStyle.Moustache;
            mouthOut = hairy ? .17f : .035f;
            lips = Strip(4);
            inside = Strip(2);
            parts.Add(head, lips, Vector3.zero, look.lipstick > 0 ? Palette.Lipsticks[look.lipstick - 1] : Color.Lerp(skinColour, Palette.Lips, .6f), .35f);
            parts.Add(head, inside, Vector3.zero, Palette.Mouth, .3f);
            Show(0, 0, Vector2.zero, 0);
        }

        /// <param name="mood">From -1, furious, to 1, delighted.</param>
        /// <param name="talk">How far the mouth is open from talking, 0 to 1.</param>
        /// <param name="gaze">Where the eyes point, in degrees to the right and up.</param>
        public void Show(float mood, float talk, Vector2 gaze, float deltaTime)
        {
            nextBlink -= deltaTime;
            if (nextBlink < 0) { blink = 1; nextBlink = Random.Range(1.6f, 5.5f); }
            blink = Mathf.MoveTowards(blink, 0, deltaTime * 7);

            float joy = Mathf.Max(0, mood), anger = Mathf.Max(0, -mood);
            float open = Mathf.Clamp01(look.alertness + .12f * joy - .12f * anger) * (1 - blink);
            for (int i = 0; i < 2; i++)
            {
                int side = i == 0 ? -1 : 1;
                upperLids[i].localRotation = Quaternion.Euler(Mathf.Lerp(-62, 48, open), 0, side * anger * 13);
                lowerLids[i].localRotation = Quaternion.Euler(Mathf.Lerp(-52, -14, Mathf.Max(joy * .85f, anger * .55f)), 0, 0);
                pupils[i].localRotation = Quaternion.Euler(-gaze.y, -gaze.x, 0);
                brows[i].localPosition = browHomes[i] + new Vector3(-side * anger * .07f, joy * .16f - anger * .15f, -anger * .03f);
                brows[i].localRotation = Quaternion.Euler(0, -side * 20, side * (anger * 27 - joy * 9 - 3));
            }
            skin.color = Color.Lerp(skinColour, Palette.Flush, Mathf.Max(0, anger - .35f) * .55f);

            float halfWidth = .5f * look.mouthWidth * (1 + joy * .28f - anger * .1f - talk * .15f);
            float middle = -.86f * look.chinLength - joy * .05f, grin = Mathf.Max(0, joy - .45f) * .3f;
            float up = grin * .15f + talk * .1f, down = grin + talk * .24f, bend = mood * .3f + .02f;
            for (int i = 0; i < MouthPoints; i++)
            {
                float s = 2f * i / (MouthPoints - 1) - 1, bulge = 1 - s * s, x = s * halfWidth;
                float line = middle + bend * (s * s - .35f), lip = (.035f + .055f * bulge) * look.lips;
                float top = line + up * bulge, bottom = line - down * bulge;
                lipVertices[i * 4] = shape.Front(x, top + lip, mouthOut);
                lipVertices[i * 4 + 1] = shape.Front(x, top, mouthOut + .05f);
                lipVertices[i * 4 + 2] = shape.Front(x, bottom, mouthOut + .05f);
                lipVertices[i * 4 + 3] = shape.Front(x, bottom - lip * 1.15f, mouthOut);
                insideVertices[i * 2] = shape.Front(x, top + .01f, mouthOut + .02f);
                insideVertices[i * 2 + 1] = shape.Front(x, bottom - .01f, mouthOut + .02f);
            }
            Apply(lips, lipVertices);
            Apply(inside, insideVertices);
        }

        private static void Apply(Mesh mesh, Vector3[] vertices)
        {
            mesh.vertices = vertices;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
        }

        /// <summary>Rows of points along the mouth. The lips leave out the middle gap, which is where the inside shows.</summary>
        private static Mesh Strip(int across)
        {
            var triangles = new System.Collections.Generic.List<int>();
            for (int i = 0; i + 1 < MouthPoints; i++)
                for (int j = 0; j + 1 < across; j += 2)
                {
                    int a = i * across + j, b = a + across;
                    triangles.AddRange(new[] { a, b, a + 1, a + 1, b, b + 1 });
                }
            var mesh = new Mesh { vertices = new Vector3[MouthPoints * across] };
            mesh.SetTriangles(triangles, 0);
            mesh.MarkDynamic();
            return mesh;
        }

        private static Mesh Dome(float radius)
        {
            var profile = new Vector2[9];
            for (int i = 0; i < 9; i++) profile[i] = new Vector2(i == 8 ? 0 : radius * Mathf.Cos(Mathf.PI / 16 * i), radius * Mathf.Sin(Mathf.PI / 16 * i));
            return Lathe(22, true, profile);
        }
    }
}
