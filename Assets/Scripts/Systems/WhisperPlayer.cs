using System.Collections;
using UnityEngine;

namespace PilgrimsProgress.Systems
{
    public class WhisperPlayer : MonoBehaviour
    {
        [SerializeField] private WhisperLine[] lines;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private TMPro.TextMeshProUGUI subtitleText;

        public void PlaySequence()
        {
            StopAllCoroutines();
            if (lines is { Length: > 0 })
            {
                StartCoroutine(PlayRoutine());
            }
        }

        private IEnumerator PlayRoutine()
        {
            foreach (var line in lines)
            {
                if (!line) continue;
                subtitleText?.SetText(line.text);
                if (line.voiceOver)
                {
                    audioSource.clip = line.voiceOver;
                    audioSource.Play();
                    yield return new WaitForSeconds(audioSource.clip.length + line.delayAfterSeconds);
                }
                else
                {
                    yield return new WaitForSeconds(line.delayAfterSeconds);
                }
            }

            subtitleText?.SetText(string.Empty);
        }
    }
}
