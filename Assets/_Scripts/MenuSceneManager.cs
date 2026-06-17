using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuSceneManager : MonoBehaviour
{
    string gameSceneToLoad = "Assets/Scenes/MainScene.unity";

    public void StartGame()
    {
        var op = SceneManager.LoadSceneAsync(gameSceneToLoad, LoadSceneMode.Single);
        op.completed += (AsyncOperation obj) =>
        {
            Scene loadedScene = SceneManager.GetSceneByPath(gameSceneToLoad);
            Debug.Log($"{gameSceneToLoad} finished loading (build index: {loadedScene.buildIndex}).");
            Debug.Log($"It has {loadedScene.rootCount} root(s).");
            Debug.Log($"There are now {SceneManager.loadedSceneCount} Scenes open.");
        };
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    private void OnDestroy()
    {
        // When closing the Scene containing this MonoBehaviour we also remove the Scene we loaded
        SceneManager.UnloadSceneAsync(gameSceneToLoad);
    }
}
