using UnityEngine;

// One place to play sounds. Put it on a GameObject in the first scene (MainMenu); it survives scene loads.
// Code:    AudioManager.PlaySfx(clip);  AudioManager.PlayMusic(clip);
// Button:  OnClick > AudioManager > Sfx (AudioClip)
public class AudioManager : MonoBehaviour
{
    public AudioClip startMusic; // optional, starts on load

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

        if (startMusic != null) PlayMusic(startMusic);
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

    // For UI Button OnClick in the Inspector (it cannot call static methods).
    public void Sfx(AudioClip clip) => PlaySfx(clip);
}
