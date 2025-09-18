using UnityEngine;

namespace PilgrimsProgress.Environment
{
    public abstract class Interactable : MonoBehaviour
    {
        [SerializeField] private string prompt;
        [SerializeField] private AudioSource interactionAudio;

        public string Prompt => prompt;

        public void TryInteract(GameObject activator)
        {
            if (!enabled) return;
            if (CanInteract(activator))
            {
                OnInteract(activator);
                interactionAudio?.Play();
            }
        }

        protected virtual bool CanInteract(GameObject activator) => true;

        protected abstract void OnInteract(GameObject activator);
    }
}
