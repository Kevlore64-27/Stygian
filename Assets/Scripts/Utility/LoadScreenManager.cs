/*----------------------------------------------------------------------*\
 * 
 *  Aaralyn Pennings
 *  Jan. 12, 2026
 *  
 *  This script should be in _Persistent, and is used to mask backend operations with a UI loading screen
 * 
\*----------------------------------------------------------------------*/

using System.Collections;
using UnityEngine;


[RequireComponent(typeof(CanvasGroup))]
public class LoadScreenManager : MonoBehaviour
{
    /*--------------------------------------------------------------*\
     *  
     *      Variables
     *  
    \*--------------------------------------------------------------*/

    // Singleton
    private static LoadScreenManager instance;
    public static LoadScreenManager Instance
    {
        get
        {
            if (!instance) instance = FindAnyObjectByType<LoadScreenManager>();
            return instance;
        }
    }

    // Status
    private CanvasGroup canvasGroup;

    /*--------------------------------------------------------------*\
     *  
     *      Functions
     *  
    \*--------------------------------------------------------------*/

    //--------------------------------------
    // Intialization
    private void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    //--------------------------------------
    // Makes the LoadingScreen opaque
    public void SetToVisible()
    {
        if (canvasGroup != null) canvasGroup.alpha = 1f;
    }

    //--------------------------------------
    // This tweens in and out depending on it's current state
    public IEnumerator TweenLoadingScreen(bool tweenIn, float timeForTweenToFinish, float delay = 0)
    {
        //EventManager.Instance.fire_Scene_LoadingScreenBegan();
        if (delay > 0) yield return new WaitForSeconds(delay);



        //bool goalAlreadyMet = false;
        float increment = 1 / timeForTweenToFinish;
        
        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();

        float currentAlpha = canvasGroup.alpha;
        float alphaGoal;

        switch (tweenIn)
        {
            case false:
                alphaGoal = 0;
                //currentAlpha = 1;
                increment = -increment;
                break;
            case true:
                //currentAlpha = 0;
                alphaGoal = 1;
                break;
        }

        do
        {
            currentAlpha += (increment * Time.deltaTime);
            canvasGroup.alpha = Mathf.Clamp(currentAlpha, 0, 1);
            yield return null;
        }
        while (alphaGoal == 0 ? (canvasGroup.alpha > 0.001) : (canvasGroup.alpha < 0.999));
        canvasGroup.alpha = alphaGoal;
        //EventManager.Instance.fire_Scene_LoadingScreenComplete();
    }
}