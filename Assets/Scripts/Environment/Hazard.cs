using UnityEngine;
using PilgrimsProgress.Systems;

namespace PilgrimsProgress.Environment
{
    public class Hazard : MonoBehaviour
    {
        [SerializeField] private CheckpointManager checkpointManager;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            checkpointManager?.RequestRespawn();
        }
    }
}
