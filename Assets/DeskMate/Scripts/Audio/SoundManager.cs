using UnityEngine;

namespace DeskMate
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class SoundManager : MonoBehaviour
    {
        public const string FocusStartEvent = "focus_start";
        public const string FocusEndEvent = "focus_end";

        [SerializeField] private AudioClip focusStartClip;
        [SerializeField] private AudioClip focusEndClip;

        private AudioSource audioSource;
        private bool soundEnabled = true;

        public string LastPlayedEventId { get; private set; } = string.Empty;

        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f;
        }

        public void Configure(AppSettings settings)
        {
            soundEnabled = settings == null || settings.soundEnabled;
            audioSource.volume = settings == null ? 0.5f : settings.volume;
        }

        public void PlayEvent(string eventId)
        {
            if (string.IsNullOrEmpty(eventId) || !soundEnabled)
            {
                return;
            }

            LastPlayedEventId = eventId;
            AudioClip clip = ResolveClip(eventId);

            if (clip != null)
            {
                audioSource.PlayOneShot(clip);
                return;
            }

            audioSource.PlayOneShot(CreateTone(eventId));
        }

        private AudioClip ResolveClip(string eventId)
        {
            switch (eventId)
            {
                case FocusStartEvent:
                    return focusStartClip;
                case FocusEndEvent:
                    return focusEndClip;
                default:
                    return null;
            }
        }

        private static AudioClip CreateTone(string eventId)
        {
            const int sampleRate = 22050;
            const float lengthSeconds = 0.18f;
            int sampleCount = Mathf.CeilToInt(sampleRate * lengthSeconds);
            var samples = new float[sampleCount];
            float frequency = eventId == FocusEndEvent ? 660f : 523.25f;

            for (int i = 0; i < sampleCount; i++)
            {
                float t = i / (float)sampleRate;
                float envelope = Mathf.Clamp01(1f - t / lengthSeconds);
                samples[i] = Mathf.Sin(2f * Mathf.PI * frequency * t) * 0.18f * envelope;
            }

            AudioClip clip = AudioClip.Create($"generated_{eventId}", sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
