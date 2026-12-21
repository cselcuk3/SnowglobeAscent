// Written with Antigravity (Gemini); reviewed/edited for Snowglobe Ascent: Shared runtime obstacle/world modifiers updated by WorldPactManager and read by all parkour elements.
using System;
using UnityEngine;

namespace SnowglobeAscent
{
    public static class WorldModifiers
    {
        public static float ObstacleSpeedMult = 1.0f;
        public static float JumpPadMult = 1.0f;
        public static float WindForceMult = 1.0f;
        public static float CrumbleDelaySec = 0.0f;
        public static float SnowIntensity = 1.0f;
        public static float FogDensity = 0.005f;
        public static float GlobeShakeInterval = 0.0f;
        public static bool IceBridgeActive = false;
        public static Color SkyTint = new Color(0.62f, 0.78f, 0.94f, 1f);

        public static event Action OnModifiersChanged;

        public static void ResetDefaults()
        {
            ObstacleSpeedMult = 1.0f;
            JumpPadMult = 1.0f;
            WindForceMult = 1.0f;
            CrumbleDelaySec = 0.0f;
            SnowIntensity = 1.0f;
            FogDensity = 0.005f;
            GlobeShakeInterval = 0.0f;
            IceBridgeActive = false;
            SkyTint = new Color(0.62f, 0.78f, 0.94f, 1f);
            NotifyChanged();
        }

        public static void NotifyChanged()
        {
            OnModifiersChanged?.Invoke();
        }
    }
}
