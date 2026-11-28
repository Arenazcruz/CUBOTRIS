using UnityEngine;

namespace Cubotris.Gameplay
{
    public enum AudioChannel { Effects, Music }

    [DisallowMultipleComponent, RequireComponent(typeof(AudioSource))]
    public sealed class AudioVolumeBinding : MonoBehaviour
    {
        [SerializeField] private AudioChannel channel;
        private AudioSource source;

        private void OnEnable()
        {
            source = GetComponent<AudioSource>();
            AudioVolumes.Changed += Refresh;
            Refresh();
        }

        private void OnDisable() => AudioVolumes.Changed -= Refresh;
        private void Refresh() => source.volume = channel == AudioChannel.Music ? AudioVolumes.Music : AudioVolumes.Effects;
    }
}
