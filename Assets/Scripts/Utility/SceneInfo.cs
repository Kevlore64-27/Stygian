/*----------------------------------------------------------------------*\
 * 
 *  Aaralyn Pennings
 *  Jan. 15, 2026
 *  
 *  This is an object used by SceneManager to help distinguish a scene's individual settings
 * 
\*----------------------------------------------------------------------*/
using System;
using UnityEngine;

[Serializable]
public class SceneInfo
{
    [Tooltip("Name of the scene this information is associated with.")]
    [SerializeField] private string sceneName;
    [Tooltip("When this scene is loaded, the cursor will be set to this state.")]
    [SerializeField] private CursorLockMode cursorState = CursorLockMode.Confined;
    [Tooltip("When this scene is loaded, should the player object be active?")]
    [SerializeField] private bool playerIsActive = false;

    public string Name { get { return sceneName; } }
    public CursorLockMode CursorState { get { return cursorState; } private set { cursorState = value; } }
    public bool PlayerIsActive { get { return playerIsActive; } private set { playerIsActive = value; } }
}

[Serializable]
public class SceneInfoList
{
    [SerializeField] SceneInfo[] list;  // no scenes should be added at runtime, so there is no need to be dynamic
    public int Length => list.Length;

    public SceneInfo GetSceneByName(string name)
    {
        SceneInfo temp = null;

        foreach (SceneInfo scene in list)
        {
            if (scene.Name == name)
            {
                temp = scene;
                break;
            }
        }
        return temp;
    }

    public SceneInfo GetSceneByIndex(int index)
    {
        SceneInfo temp = null;
        try
        {
            temp = list[index];
        }
        catch
        {
            Debug.LogError($"Out of bounds! Attempted to get slot [{index}] from a list with a length of [{list.Length}]");
        }
        return temp;
    }
}