// Written with Antigravity (Gemini); reviewed/edited for Snowglobe Ascent: Pointer-enter UI Hover sound trigger attached to UI Buttons routed through AudioManager UI Mixer group.
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SnowglobeAscent
{
    public class UIButtonHoverAudio : MonoBehaviour, IPointerEnterHandler
    {
        private Button _button;

        private void Awake()
        {
            _button = GetComponent<Button>();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (_button != null && !_button.interactable) return;
            AudioManager.Instance?.PlayUiHover();
        }
    }
}
