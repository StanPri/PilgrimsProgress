using UnityEngine;

namespace PilgrimsProgress.Environment
{
    public class LanternPuzzle : Interactable
    {
        [Header("Puzzle Setup")]
        [SerializeField] private Transform lantern;
        [SerializeField] private Transform loweredPosition;
        [SerializeField] private float lowerSpeed = 2f;
        [SerializeField] private GameObject[] revealObjects;
        [SerializeField] private Light2DController lightController;

        private bool activated;

        protected override bool CanInteract(GameObject activator) => !activated;

        protected override void OnInteract(GameObject activator)
        {
            activated = true;
            if (lightController)
            {
                lightController.BeginGlow();
            }
            foreach (var go in revealObjects)
            {
                if (go) go.SetActive(true);
            }
            StartCoroutine(LowerLantern());
        }

        private System.Collections.IEnumerator LowerLantern()
        {
            if (!lantern || !loweredPosition) yield break;
            Vector3 start = lantern.position;
            Vector3 end = loweredPosition.position;
            float t = 0f;

            while (t < 1f)
            {
                t += Time.deltaTime * lowerSpeed;
                lantern.position = Vector3.Lerp(start, end, t);
                yield return null;
            }
        }
    }
}
