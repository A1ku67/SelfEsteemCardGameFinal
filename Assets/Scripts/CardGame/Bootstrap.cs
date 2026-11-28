using UnityEngine;

namespace SelfEsteem
{
    /// <summary>
    /// Spawns the card game automatically when you press Play, so no scene setup is needed.
    /// If you'd rather place it by hand, add a GameManager to a GameObject and this will skip itself.
    /// </summary>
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
