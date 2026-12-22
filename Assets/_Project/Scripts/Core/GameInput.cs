// Written with Antigravity (Gemini); reviewed/edited for Snowglobe Ascent: Unified Unity 6 New Input System (Keyboard.current & Mouse.current) wrapper for zero-legacy-dependency input.
using UnityEngine;
using UnityEngine.InputSystem;

namespace SnowglobeAscent
{
    public static class GameInput
    {
        public static Vector2 GetMoveVector()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null) return Vector2.zero;

            float x = 0f;
            float y = 0f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) x += 1f;
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) x -= 1f;
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) y += 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) y -= 1f;

            Vector2 v = new Vector2(x, y);
            if (v.sqrMagnitude > 1f) v.Normalize();
            return v;
        }

        public static Vector2 GetMouseDelta()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null) return Vector2.zero;
            // Scale raw pixel delta to match smooth 3rd-person orbit sensitivity
            return mouse.delta.ReadValue() * 0.12f;
        }

        public static float GetMouseScrollY()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null) return 0f;
            return mouse.scroll.ReadValue().y * 0.004f;
        }

        public static bool JumpPressedThisFrame()
        {
            Keyboard kb = Keyboard.current;
            return kb != null && kb.spaceKey.wasPressedThisFrame;
        }

        public static bool DashPressedThisFrame()
        {
            Keyboard kb = Keyboard.current;
            return kb != null && (kb.leftShiftKey.wasPressedThisFrame || kb.rightShiftKey.wasPressedThisFrame || kb.eKey.wasPressedThisFrame);
        }

        public static bool InteractPressedThisFrame()
        {
            Keyboard kb = Keyboard.current;
            return kb != null && kb.fKey.wasPressedThisFrame;
        }

        public static bool PausePressedThisFrame()
        {
            Keyboard kb = Keyboard.current;
            return kb != null && kb.escapeKey.wasPressedThisFrame;
        }

        public static bool ToggleHelpPressedThisFrame()
        {
            Keyboard kb = Keyboard.current;
            return kb != null && kb.hKey.wasPressedThisFrame;
        }

        public static bool SubmitPressedThisFrame()
        {
            Keyboard kb = Keyboard.current;
            return kb != null && (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame);
        }
    }
}
