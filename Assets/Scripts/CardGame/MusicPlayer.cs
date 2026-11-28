using UnityEngine;

namespace SelfEsteem
{
    /// <summary>Crossfades boss and chill music.</summary>
    public class MusicPlayer : MonoBehaviour
    {
        AudioSource boss, chill;
        GameManager game;
        float chillAmount; // 0 boss, 1 chill

        void Start()
        {
            // Make sure audio can be heard
            if (FindObjectOfType<AudioListener>() == null)
                gameObject.AddComponent<AudioListener>();

            game = GetComponent<GameManager>();
            boss = MakeSource(GameSettings.MusicTrack);
            chill = MakeSource(GameSettings.ChillMusicTrack);
            UpdateVolumes();
        }

        void Update()
        {
            // Crossfade by Self-Esteem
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

        // Looping music track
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
