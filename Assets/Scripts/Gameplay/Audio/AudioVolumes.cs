using System;
using UnityEngine;

namespace Cubotris.Gameplay
{
    public static class AudioVolumes
    {
        public const string MusicKey = "Cubotris.Audio.MusicVolumePercent";
        public const string EffectsKey = "Cubotris.Audio.EffectsVolumePercent";
        public const int DefaultMusic = 70;
        public const int DefaultEffects = 80;
        public static event Action Changed;
        public static float Music => Read(MusicKey, DefaultMusic) / 100f;
        public static float Effects => Read(EffectsKey, DefaultEffects) / 100f;

        public static int Read(string key, int fallback) => Mathf.Clamp(PlayerPrefs.GetInt(key, fallback), 0, 100);

        public static void Save(string key, int percentage)
        {
            PlayerPrefs.SetInt(key, Mathf.Clamp(percentage, 0, 100));
            PlayerPrefs.Save();
            Changed?.Invoke();
        }
    }
}
