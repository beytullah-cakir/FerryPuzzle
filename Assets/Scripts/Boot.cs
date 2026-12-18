using UnityEngine;
using UnityEngine.SceneManagement;

// First scene in the build: starts the CrazyGames SDK, loads the saved level, then opens the menu.
// The SDK must be ready before anything reads the save, so this runs before every other scene.
public class Boot : MonoBehaviour
{
    public string nextScene = "MainMenu";

    void Start()
    {
        CrazyGamesBridge.Init(() =>
        {
            LevelLoader.LoadProgress();
            SceneManager.LoadScene(nextScene);
        });
    }
}
