using UnityEngine;

namespace PilgrimsProgress.Systems
{
    [CreateAssetMenu(menuName = "PilgrimsProgress/Whisper Line", fileName = "WhisperLine")]
    public class WhisperLine : ScriptableObject
    {
        [TextArea] public string text;
        public AudioClip voiceOver;
        [Range(0f, 10f)] public float delayAfterSeconds = 2f;
    }
}
