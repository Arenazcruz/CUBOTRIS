using UnityEngine;
using UnityEngine.UI;
using Cubotris.Gameplay;

namespace Cubotris.UI
{
    [DisallowMultipleComponent]
    public sealed class OptionsController : MonoBehaviour
    {
        public const string MusicVolumeKey = AudioVolumes.MusicKey;
        public const string EffectsVolumeKey = AudioVolumes.EffectsKey;
        public const int DefaultMusicVolume = AudioVolumes.DefaultMusic;
        public const int DefaultEffectsVolume = AudioVolumes.DefaultEffects;

        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider effectsSlider;
        [SerializeField] private Text musicValueText;
        [SerializeField] private Text effectsValueText;

        public static float MusicVolume => AudioVolumes.Music;
        public static float EffectsVolume => AudioVolumes.Effects;

        private void OnEnable()
        {
            // Loading must not invoke slider callbacks or replace existing preferences with defaults.
            UpdateControl(musicSlider, musicValueText, ReadPercentage(MusicVolumeKey, DefaultMusicVolume));
            UpdateControl(effectsSlider, effectsValueText, ReadPercentage(EffectsVolumeKey, DefaultEffectsVolume));
        }

        public void SetMusicVolume(float value)
        {
            int percentage = Mathf.RoundToInt(Mathf.Clamp(value, 0f, 100f));
            UpdateControl(musicSlider, musicValueText, percentage);
            SavePercentage(MusicVolumeKey, percentage);
        }

        public void SetEffectsVolume(float value)
        {
            int percentage = Mathf.RoundToInt(Mathf.Clamp(value, 0f, 100f));
            UpdateControl(effectsSlider, effectsValueText, percentage);
            SavePercentage(EffectsVolumeKey, percentage);
        }

        private static int ReadPercentage(string key, int defaultValue)
        {
            return Mathf.Clamp(PlayerPrefs.GetInt(key, defaultValue), 0, 100);
        }

        private static void UpdateControl(Slider slider, Text label, int percentage)
        {
            slider.SetValueWithoutNotify(percentage);
            label.text = percentage + " %";
        }

        private static void SavePercentage(string key, int percentage)
        {
            AudioVolumes.Save(key, percentage);
        }
    }
}
