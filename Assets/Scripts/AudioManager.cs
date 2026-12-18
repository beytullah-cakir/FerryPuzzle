using UnityEngine;
using UnityEngine.SceneManagement;

// One place to play sounds. Put it on a GameObject in the first scene (MainMenu); it survives scene loads.
// Code:    AudioManager.PlaySfx(clip);  AudioManager.PlayMusic(clip);
// Button:  OnClick > AudioManager > Sfx (AudioClip)
public class AudioManager : MonoBehaviour
{
    public AudioClip startMusic; // background loop; starts on load, keeps playing across scenes
    [SerializeField, Range(0f, 1f)] float musicVolume = 1f;
    [SerializeField, Range(0f, 1f)] float sfxVolume = 1f;

    static AudioManager instance;
    AudioSource music;
    AudioSource sfx;

    void Awake()
    {
        if (instance != null) { Destroy(gameObject); return; } // the scene was loaded again: keep the first one
        instance = this;
        DontDestroyOnLoad(gameObject);

        music = gameObject.AddComponent<AudioSource>();
        music.loop = true;
        music.playOnAwake = false;
        sfx = gameObject.AddComponent<AudioSource>();
        sfx.playOnAwake = false;
        ApplyVolumes();

        if (startMusic != null) PlayMusic(startMusic);

        // A Victory/Lose panel stops the music; the next scene brings it back.
        SceneManager.sceneLoaded += (_, _) => ResumeMusic();
    }

    // Lets the Inspector sliders take effect while the game runs.
    void OnValidate() => ApplyVolumes();

    void ApplyVolumes()
    {
        if (music != null) music.volume = musicVolume;
        if (sfx != null) sfx.volume = sfxVolume;
    }

    public static void PlaySfx(AudioClip clip, float volume = 1f)
    {
        if (instance == null || clip == null) return;
        instance.sfx.PlayOneShot(clip, volume);
    }

    public static void PlayMusic(AudioClip clip)
    {
        if (instance == null || instance.music.clip == clip) return; // already playing this track
        instance.music.clip = clip;
        instance.music.Play();
    }

    public static void StopMusic()
    {
        if (instance != null) instance.music.Stop();
    }

    public static void ResumeMusic()
    {
        if (instance != null && instance.music.clip != null && !instance.music.isPlaying) instance.music.Play();
    }

    // For UI Button OnClick in the Inspector (it cannot call static methods).
    public void Sfx(AudioClip clip) => PlaySfx(clip);
}
