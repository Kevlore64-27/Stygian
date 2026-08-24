/*----------------------------------------------------------------------*\
 * 
 *  Aaralyn Pennings
 *  Jan. 12, 2026
 *  
 *  This script is used to load scenes while maintaining _Persistent
 *  This is different from UnityEngine.SceneManagement.SceneManager, hence the "Custom" prefix
 * 
\*----------------------------------------------------------------------*/

using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CustomSceneManager : MonoBehaviour
{
    /*----------------------------------------------------------------------*\
     * 
     *      Variables
     * 
    \*----------------------------------------------------------------------*/

    // Singleton
    private static CustomSceneManager instance;
    public static CustomSceneManager Instance
    {
        get
        {
            if (!instance) instance = FindAnyObjectByType<CustomSceneManager>();
            return instance;
        }
    }

    // Scenes
    [SerializeField] private SceneInfoList sceneList = new SceneInfoList();
    public int SceneListLength => sceneList.Length;
    public string GetSceneName(int i)
    {
        var temp = sceneList.GetSceneByIndex(i);
        return (temp == null ? "null" : temp.Name);
    }

    private string currentSceneName;
    public string CurrentSceneName => currentSceneName;

    [SerializeField] private bool firstSceneOverride = false;
    [SerializeField] private string firstSceneName;

    //Settings
    [Header("Loading Screen Settings")]
    [Tooltip("When enabled, the loading screen will fade in and out, hiding the scene switch.")]
    [SerializeField] private bool loadingScreenEnabled = true;
    [Tooltip("The total amount of seconds it takes for a single tweenIn/Out to finish")]
    [SerializeField] private float timeForTweenToFinish = 0.5f;
    [Tooltip("The total amount of seconds it takes to tween out after tweening in")]
    [SerializeField] private float timeBetweenTweens = 0.1f;

#if UNITY_EDITOR
    // Debug
    [Header("Debug Settings")]
    public bool printDebugLogs = true;
#endif

    // Status
    static private bool isLoading = false;
    static public bool IsLoading { get { return isLoading; } }

    [Header("References")]
    [SerializeField] private GameObject playerParentToDisable;
    [SerializeField] private Camera backupCamera;

    //Delegates
    public delegate void OnSceneLoadStart();
    public OnSceneLoadStart StartSceneLoad;

    public delegate void OnSceneLoadFinish();
    public OnSceneLoadStart FinishSceneLoad;

    public static event Action<CursorLockMode> ChangeCursorLock;

    /*----------------------------------------------------------------------*\
     * 
     *      Functions
     * 
    \*----------------------------------------------------------------------*/

    //--------------------------------------
    // Intialize values
    private void Awake()
    {
        // Instance
        if (instance == null) { instance = this; }
        isLoading = false;

        ChangeCursorLock += CursorTypeChange;

        if (firstSceneOverride)
            LoadScene(firstSceneName, true);
        else 
            LoadScene("MainMenu", true);
    }

    //--------------------------------------
    // This can be called from other places to load scenes
    public void LoadSceneByIndex(int sceneIndex, bool isFirstScene = false)
    {
        if (!isLoading)
        {
            SceneInfo info = sceneList.GetSceneByIndex(sceneIndex);
            if (info != null)
            {
                if (isFirstScene && loadingScreenEnabled) LoadScreenManager.Instance.SetToVisible();
                StartCoroutine(BeginLoadingScene(info.Name));
            }
        }
    }

    //--------------------------------------
    // This can be called from other places to load scenes
    public void LoadScene(string sceneName, bool isFirstScene = false)
    {
        if (!isLoading)
        {
            if (isFirstScene && loadingScreenEnabled) LoadScreenManager.Instance.SetToVisible();
            StartCoroutine(BeginLoadingScene(sceneName));
        }
    }

    //--------------------------------------
    // This allows other Scripts to change the cursorType
    public void ChangeCursorTypeTemp(CursorLockMode newCursorLockType)
    {
        ChangeCursorLock?.Invoke(newCursorLockType);
    }

    private void CursorTypeChange(CursorLockMode cursor)
    {
        Cursor.lockState = cursor;

        if (cursor == CursorLockMode.Locked)
            Cursor.visible = false;
        else if (cursor == CursorLockMode.Confined)
            Cursor.visible = true;
        
    }

    //--------------------------------------
    // This handles loading scenes
    private IEnumerator BeginLoadingScene(string sceneName, bool isFirstScene = false)
    {
        isLoading = true;

        // Loading started!
        StartSceneLoad?.Invoke();


        // Get scene from list
        SceneInfo sceneToLoad = sceneList.GetSceneByName(sceneName);
        if (sceneToLoad != null)
        {
#if UNITY_EDITOR
            //+++++++++++++++++++++++ DEBUG
            if (printDebugLogs) Debug.Log($"Can load whitebox {sceneName}!");
#endif
            TogglePlayerObjects(false);

            //******* Wait for loading screen to finish
            if (loadingScreenEnabled && !isFirstScene) yield return LoadScreenManager.Instance.StartCoroutine(LoadScreenManager.Instance.TweenLoadingScreen(true, timeForTweenToFinish));

#if UNITY_EDITOR
            //+++++++++++++++++++++++ DEBUG
            if (printDebugLogs) Debug.Log($"Attempting to unload \"{currentSceneName}\"");
#endif
            //******* Unload a level
            if (!string.IsNullOrEmpty(currentSceneName))    // Make sure there is a current level to unload
            {
                // Start unloading the scene
                AsyncOperation asyncUnload = SceneManager.UnloadSceneAsync(currentSceneName);
                do { yield return null; }
                while (!asyncUnload.isDone);
            }

            //******* Ready to load the next scene!
            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            do { yield return null; }
            while (!asyncLoad.isDone);


            //******* Load is complete!
            // Set the level that was just loaded to the active scene
            SceneManager.SetActiveScene(SceneManager.GetSceneByName(sceneName));
            currentSceneName = sceneName;

            //*******  Adjust variables based on scene settings
            ChangeCursorLock?.Invoke(sceneToLoad.CursorState);
            TogglePlayerObjects(sceneToLoad.PlayerIsActive);


            // Loading ended!
            FinishSceneLoad?.Invoke();


            //******* Wait for loading screen to finish
            if (loadingScreenEnabled) yield return LoadScreenManager.Instance.TweenLoadingScreen(false, timeForTweenToFinish, timeBetweenTweens);
        }
        else
        {
#if UNITY_EDITOR
            //+++++++++++++++++++++++ DEBUG
            if (printDebugLogs) Debug.LogWarning($"Could not find {sceneName} in list of scenes! Check spelling and cases.");
#endif
        }

        isLoading = false;
        yield return null;
    }

    // Sets player objects active/deactive
    private void TogglePlayerObjects(bool active)
    {
        backupCamera.gameObject.SetActive(!active);
        playerParentToDisable.SetActive(active);
    }
}