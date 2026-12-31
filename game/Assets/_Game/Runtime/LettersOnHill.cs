using System.Collections;
using UnityEngine;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>Big letters on a hill that fall over one by one, and somebody who puts up cardboard ones instead.</summary>
    public sealed class LettersOnHill : MonoBehaviour
    {
        [Tooltip("Turned around their feet when they fall.")]
        [SerializeField] private Transform[] letters;
        [SerializeField] private Transform[] cardboard;
        [SerializeField] private Figure figurePrefab;
        [Tooltip("Where the worker waits.")]
        [SerializeField] private Transform van;
        [SerializeField] private float workerScale = .38f;
        private Figure worker;

        private void Start()
        {
            worker = Instantiate(figurePrefab, van.position, Quaternion.identity, transform);
            worker.Build(new Appearance { top = 7, trousers = 0, headwear = Headwear.Cap, beard = BeardStyle.Stubble });
            worker.transform.localScale *= workerScale;
            StartCoroutine(Work());
        }

        private IEnumerator Work()
        {
            int[] order = { 4, 0, 7, 2, 8, 5, 1, 6, 3 };
            while (true)
            {
                for (int i = 0; i < letters.Length; i++)
                {
                    letters[i].gameObject.SetActive(true);
                    letters[i].localRotation = Quaternion.identity;
                    cardboard[i].gameObject.SetActive(false);
                }
                worker.Mood = .4f;
                yield return new WaitForSeconds(3);
                foreach (int i in order)
                {
                    yield return Fall(letters[i], .9f);
                    worker.Mood -= .16f;
                    yield return new WaitForSeconds(.5f);
                    yield return Send(new Vector3(letters[i].position.x, van.position.y, van.position.z));
                    worker.HandsUp = true;
                    yield return new WaitForSeconds(.5f);
                    letters[i].gameObject.SetActive(false);
                    cardboard[i].gameObject.SetActive(true);
                    for (float t = 0; t < 1; t += Time.deltaTime * 2)
                    {
                        cardboard[i].localRotation = Quaternion.Euler(Mathf.Lerp(-90, 0, Mathf.SmoothStep(0, 1, t)), 0, 0);
                        yield return null;
                    }
                    cardboard[i].localRotation = Quaternion.Euler(0, 0, i % 2 == 0 ? 4 : -5);
                    worker.HandsUp = false;
                    yield return new WaitForSeconds(.6f);
                }
                yield return Send(van.position);
                yield return new WaitForSeconds(4);
                // One gust, and there goes the whole week.
                for (int i = 0; i < cardboard.Length; i++) { StartCoroutine(Fall(cardboard[i], .5f)); yield return new WaitForSeconds(.12f); }
                worker.Mood = -1;
                worker.HandsUp = true;
                yield return new WaitForSeconds(3);
                worker.HandsUp = false;
            }
        }

        private IEnumerator Send(Vector3 place)
        {
            bool there = false;
            worker.WalkTo(place, () => there = true);
            while (!there) yield return null;
        }

        private static IEnumerator Fall(Transform letter, float seconds)
        {
            for (float t = 0; t < 1; t += Time.deltaTime / seconds)
            {
                // Hesitates, and then it goes, with a small bounce.
                float fall = t < .75f ? Mathf.Pow(t / .75f, 3) : 1 - .12f * Mathf.Sin((t - .75f) * 4 * Mathf.PI);
                letter.localRotation = Quaternion.Euler(-88 * fall, 0, 0);
                yield return null;
            }
            letter.localRotation = Quaternion.Euler(-88, 0, 0);
        }
    }
}
