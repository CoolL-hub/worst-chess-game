using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.SceneManagement;

public class MainSceneManager : MonoBehaviour
{
    [SerializeField] private GameObject _endGameWindow;

    private string menuSceneToLoad = "Assets/Scenes/MenuScene.unity";

    void Awake()
    {
        Assert.IsNotNull(_endGameWindow);

        _endGameWindow.SetActive(false);
    }

    void OnEnable()
    {
        if (BoardManager.Instance != null)
            BoardManager.Instance.OnGameEnd += ShowEndGameWindow;
    }

    void OnDisable()
    {
        if (BoardManager.Instance != null)
            BoardManager.Instance.OnGameEnd -= ShowEndGameWindow;
    }

    void ShowEndGameWindow()
    {
        _endGameWindow.SetActive(true);
    }

    public void StartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ExitToMenu()
    {
        StartCoroutine(LoadMenuAsync());
    }

    private System.Collections.IEnumerator LoadMenuAsync()
    {
        AsyncOperation op = SceneManager.LoadSceneAsync(menuSceneToLoad, LoadSceneMode.Single);

        while (!op.isDone)
            yield return null;

        Debug.Log("Menu loaded");
    }
}
