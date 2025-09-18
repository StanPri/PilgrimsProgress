using System.Collections.Generic;
using UnityEngine;

namespace PilgrimsProgress.Systems
{
    public class CheckpointManager : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private float respawnDelay = 1.2f;
        [SerializeField] private AnimationCurve fadeCurve = AnimationCurve.Linear(0, 0, 1, 1);
        [SerializeField] private CanvasGroup fadeCanvas;

        private readonly List<Checkpoint> checkpoints = new();
        private Checkpoint currentCheckpoint;
        private bool isRespawning;

        public void Register(Checkpoint checkpoint)
        {
            if (!checkpoint) return;
            if (checkpoints.Contains(checkpoint)) return;

            checkpoints.Add(checkpoint);
            checkpoint.Activated += OnCheckpointActivated;
        }

        private void OnDestroy()
        {
            foreach (var checkpoint in checkpoints)
            {
                if (!checkpoint) continue;
                checkpoint.Activated -= OnCheckpointActivated;
            }
        }

        private void OnCheckpointActivated(Checkpoint checkpoint)
        {
            currentCheckpoint = checkpoint;

            foreach (var cp in checkpoints)
            {
                if (cp != checkpoint)
                {
                    cp.ResetCheckpoint();
                }
            }
        }

        public void RequestRespawn()
        {
            if (!isRespawning)
            {
                StartCoroutine(RespawnRoutine());
            }
        }

        private System.Collections.IEnumerator RespawnRoutine()
        {
            isRespawning = true;
            if (fadeCanvas)
            {
                yield return Fade(1f);
            }

            if (currentCheckpoint)
            {
                player.position = currentCheckpoint.RespawnPosition;
            }

            yield return new WaitForSeconds(respawnDelay);

            if (fadeCanvas)
            {
                yield return Fade(0f);
            }

            isRespawning = false;
        }

        private System.Collections.IEnumerator Fade(float target)
        {
            if (!fadeCanvas) yield break;

            float start = fadeCanvas.alpha;
            float elapsed = 0f;

            while (!Mathf.Approximately(fadeCanvas.alpha, target))
            {
                elapsed += Time.deltaTime;
                float t = fadeCurve.Evaluate(Mathf.Clamp01(elapsed));
                fadeCanvas.alpha = Mathf.Lerp(start, target, t);
                yield return null;
            }
        }
    }
}
