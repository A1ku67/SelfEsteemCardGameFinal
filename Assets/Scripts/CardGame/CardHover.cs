using UnityEngine;
using UnityEngine.EventSystems;

namespace SelfEsteem
{
    /// <summary>
    /// When the mouse is over a card or button it grows a little,
    /// and (for cards) its info box above it appears.
    /// </summary>
    public class CardHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        const float HoverScale = 1.08f;
        const float Speed = 15f;

        public GameObject Info; // optional: shown only while hovering

        Vector3 target = Vector3.one;

        void Update() => transform.localScale = Vector3.Lerp(transform.localScale, target, Time.unscaledDeltaTime * Speed);

        public void OnPointerEnter(PointerEventData e)
        {
            target = Vector3.one * HoverScale;
            if (Info != null) Info.SetActive(true);
        }

        public void OnPointerExit(PointerEventData e)
        {
            target = Vector3.one;
            if (Info != null) Info.SetActive(false);
        }
    }
}
