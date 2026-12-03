using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuButtons : MonoBehaviour
{
    CustomSceneManager sceneManRef;

    static string GAME_START_SCENE = "TestScene";

    private void Awake()
    {
        sceneManRef = CustomSceneManager.Instance;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartGame()
    {
        sceneManRef.LoadScene(GAME_START_SCENE);
    }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        // If in unity editor, exit playmode
        UnityEditor.EditorApplication.ExitPlaymode();
#endif
    }
}
