using System;
using UnityEngine;

namespace PilgrimsProgress.Systems
{
    public class Checkpoint : MonoBehaviour
    {
        [SerializeField] private ParticleSystem activationVfx;
        [SerializeField] private AudioSource activationAudio;
        [SerializeField] private Transform respawnLocation;
        [SerializeField] private CheckpointManager checkpointManager;

        private bool activated;

        public Vector3 RespawnPosition => respawnLocation ? respawnLocation.position : transform.position;
        public event Action<Checkpoint> Activated;

        private void Awake()
        {
            checkpointManager?.Register(this);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (activated) return;
            if (!other.CompareTag("Player")) return;

            activated = true;
            activationVfx?.Play();
            activationAudio?.Play();
            Activated?.Invoke(this);
        }

        public void ResetCheckpoint()
        {
            activated = false;
        }
    }
}
