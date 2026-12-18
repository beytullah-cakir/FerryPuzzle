using UnityEngine;

// Put on the Victory and Lose panels: the background music stops while the panel is shown.
// AudioManager brings it back when the next scene loads.
public class StopMusicOnEnable : MonoBehaviour
{
    void OnEnable() => AudioManager.StopMusic();
}
