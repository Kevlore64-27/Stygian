using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

public class SaveableEntity : MonoBehaviour
{
    [SerializeField] private string id = string.Empty;

    [Tooltip("Right click this 'Saveable Entity' component and select 'Generate Id' to fill this field. " +
            "\nDO NOT write your own Id number or change what the system gives you!")]
    public string Id => id;

    // generates a unique ID that can be used to reference this object's save data
    [ContextMenu("Generate Id")]
    private void GenerateId() => id = Guid.NewGuid().ToString();
    
    // finds every component that employs our save data architecture (ISaveable) and collects data to be stored on disk by 'SavingLoading' script
    public object CaptureState()
    {
        var state = new Dictionary<string, object>();

        foreach(var saveable in GetComponents<ISaveable>())
        {
            state[saveable.GetType().ToString()] = saveable.CaptureState();
        }

        return state;
    }

    // finds every component that employs our save data architecture (ISaveable) and overwrites the old data (default data, set in inspector)
    // with data previously saved to the disk
    public void RestoreState(object state)
    {
        var stateDictionary = (Dictionary<string, object>)state;

        foreach (var saveable in GetComponents<ISaveable>())
        {
            string typeName = saveable.GetType().ToString();

            if (stateDictionary.TryGetValue(typeName, out object value))
            {
                saveable.RestoreState(value);
            }
        }
    }
}
