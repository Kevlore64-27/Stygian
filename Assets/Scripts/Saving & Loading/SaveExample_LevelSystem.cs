using System;
using Unity.VisualScripting;
using UnityEngine;

// This class is an example of how an object with data that we want saved should be set up. 
// ISaveable is always necessary, and it will want to add CaptureState and RestoreState methods. 

/// Other functions required for gameplay can still be written in classes with ISaveable. CaptureState, RestoreState, and SaveData structs 
/// which are set up with ISaveable are just what will be saved when the game is saved, and what can be overwritten when the game loads

// Step 1: create a SaveData struct with variables that we want to save. they dont have to have the same names (as they do here),
// but they do have to be the same type as the inspector variables. 

// Step 2: in CaptureState, create a new SaveData, copy all the data you want saved into it, and then return the SaveData struct you created.
// This will be used when Saving the game data

// Step 3: in RestoreState, create a saveData var and cast it as a SaveData struct, which is passed in by the method
// This copies all data passed in by the method and makes it readable to our script

// Step 4: also in RestoreState, under what we did in Step 3, assign your inspector variables with the values passed in by the method.
// This will be used when Loading game data

[RequireComponent(typeof(SaveableEntity))]
public class SaveExample_LevelSystem : MonoBehaviour, ISaveable
{
    // Inspector exposed variables, things that we use to set defaults in inspector
    [SerializeField] private int level = 1;
    [SerializeField] private int xp = 100;

    // takes the inspector exposed variables and copies them to the SaveData struct
    public object CaptureState()
    {
        /// STEP 2
        return new SaveData
        {
            level = level,
            xp = xp
        };
    }

    // takes variables within the saveData struct and applies those values to inspector exposed variables
    public void RestoreState(object state)
    {
        /// STEP 3
        var saveData = (SaveData)state;

        /// STEP 4
        level = saveData.level;
        xp = saveData.xp;
    }

    /// STEP 1
    // contains all data that should be saved 
    [Serializable]
    private struct SaveData
    {
        public int level;
        public int xp;
    }
}
