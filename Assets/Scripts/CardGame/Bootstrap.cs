using UnityEngine;

namespace SelfEsteem
{
    /// <summary>Starts the game when you press Play.</summary>
    static class Bootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Init()
        {
            if (Object.FindObjectOfType<GameManager>() != null) return;
            new GameObject("SelfEsteemCardGame").AddComponent<GameManager>();
        }
    }
}
