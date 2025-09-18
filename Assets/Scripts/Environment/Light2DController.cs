using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace PilgrimsProgress.Environment
{
    [RequireComponent(typeof(Light2D))]
    public class Light2DController : MonoBehaviour
    {
        [SerializeField] private float targetIntensity = 1.5f;
        [SerializeField] private float fadeSpeed = 1.2f;

        private Light2D light2D;
        private float initialIntensity;

        private void Awake()
        {
            light2D = GetComponent<Light2D>();
            initialIntensity = light2D.intensity;
        }

        public void BeginGlow()
        {
            StopAllCoroutines();
            StartCoroutine(FadeTo(targetIntensity));
        }

        public void ResetGlow()
        {
            StopAllCoroutines();
            StartCoroutine(FadeTo(initialIntensity));
        }

        private System.Collections.IEnumerator FadeTo(float target)
        {
            float start = light2D.intensity;
            float elapsed = 0f;

            while (!Mathf.Approximately(light2D.intensity, target))
            {
                elapsed += Time.deltaTime * fadeSpeed;
                light2D.intensity = Mathf.Lerp(start, target, elapsed);
                yield return null;
            }
        }
    }
}
