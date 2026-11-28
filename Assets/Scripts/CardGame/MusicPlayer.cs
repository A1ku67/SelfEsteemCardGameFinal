using UnityEngine;

namespace SelfEsteem
{
    /// <summary>Boss music that fades into chill music at high Self-Esteem.</summary>
    public class MusicPlayer : MonoBehaviour
    {
        AudioSource boss, chill;
        GameManager game;
        float chillAmount; // 0 = all boss music, 1 = all chill music

        void Start()
        {
            // Something has to "hear" the sound. The scene's camera usually does; if not, we do.
            if (FindObjectOfType<AudioListener>() == null)
                gameObject.AddComponent<AudioListener>();

            game = GetComponent<GameManager>();
            boss = MakeSource(GameSettings.MusicTrack);
            chill = MakeSource(GameSettings.ChillMusicTrack);
            UpdateVolumes();
        }

        void Update()
        {
            // Fade towards chill music at ChillMusicAt Self-Esteem or more, back to boss music below it
            bool wantChill = game != null && game.Esteem >= GameSettings.ChillMusicAt;
            float step = Time.deltaTime / GameSettings.MusicFadeSeconds;
            chillAmount = Mathf.MoveTowards(chillAmount, wantChill ? 1 : 0, step);
            UpdateVolumes();
        }

        void UpdateVolumes()
        {
            if (boss != null) boss.volume = GameSettings.MusicVolume * (1 - chillAmount);
            if (chill != null) chill.volume = GameSettings.MusicVolume * chillAmount;
        }

        // Both tracks loop the whole time; only their volumes change
        AudioSource MakeSource(string track)
        {
            var clip = Resources.Load<AudioClip>(track);
            if (clip == null)
            {
                Debug.LogWarning($"Music not found at Assets/Resources/{track}.wav");
                return null;
            }

            var source = gameObject.AddComponent<AudioSource>();
            source.clip = clip;
            source.loop = true;
            source.playOnAwake = false;
            source.Play();
            return source;
        }
    }
}
