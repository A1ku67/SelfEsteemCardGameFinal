using UnityEngine;

namespace SelfEsteem
{
    /// <summary>Loops the background music.</summary>
    public class MusicPlayer : MonoBehaviour
    {
        void Start()
        {
            // Something has to "hear" the sound. The scene's camera usually does; if not, we do.
            if (FindObjectOfType<AudioListener>() == null)
                gameObject.AddComponent<AudioListener>();

            var clip = Resources.Load<AudioClip>(GameSettings.MusicTrack);
            if (clip == null)
            {
                Debug.LogWarning($"Music not found at Assets/Resources/{GameSettings.MusicTrack}.wav");
                return;
            }

            var source = gameObject.AddComponent<AudioSource>();
            source.clip = clip;
            source.loop = true;
            source.volume = GameSettings.MusicVolume;
            source.playOnAwake = false;
            source.Play();
        }
    }
}
