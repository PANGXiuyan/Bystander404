using UnityEngine;
using UnityEngine.Audio;

namespace Bystander404.Sandbox
{
    /// <summary>Plays one shared 2D paper sound for committed sandbox placements.</summary>
    public sealed class SandboxPlacementAudio : MonoBehaviour
    {
        [SerializeField] private AudioClip placementClip;
        [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.48f;
        [SerializeField] private bool sfxMuted;
        [SerializeField] private AudioMixerGroup sfxOutput;

        private AudioSource source;
#if UNITY_EDITOR
        internal int PlayCount { get; private set; }
#endif

        private void Awake()
        {
            // The sandbox is a separate scene and has no gameplay camera listener.
            if (FindAnyObjectByType<AudioListener>() == null)
                gameObject.AddComponent<AudioListener>();

            if (!TryGetComponent(out source))
                source = gameObject.AddComponent<AudioSource>();

            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.outputAudioMixerGroup = sfxOutput;
        }

        internal void PlayPlacement()
        {
            if (placementClip == null || sfxMuted || sfxVolume <= 0f ||
                AudioListener.pause || AudioListener.volume <= 0f)
                return;

            source.PlayOneShot(placementClip, sfxVolume);
#if UNITY_EDITOR
            PlayCount++;
#endif
        }
    }
}
