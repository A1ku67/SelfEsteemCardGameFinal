using UnityEngine;
using UnityEngine.EventSystems;

namespace SelfEsteem
{
    /// <summary>Makes a card or button grow a little when the mouse is over it.</summary>
    public class CardHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        const float HoverScale = 1.08f;
        const float Speed = 15f;

        Vector3 target = Vector3.one;

        void Update() => transform.localScale = Vector3.Lerp(transform.localScale, target, Time.unscaledDeltaTime * Speed);

        public void OnPointerEnter(PointerEventData e) => target = Vector3.one * HoverScale;
        public void OnPointerExit(PointerEventData e) => target = Vector3.one;
    }
}
