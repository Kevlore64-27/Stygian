using UnityEngine;

/// <summary>
/// Contains methods for saving object data using a SaveData struct containing all data that should be saved. 
/// </summary>


public interface ISaveable
{
    object CaptureState();

    void RestoreState(object state);
}
