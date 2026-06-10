using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

public class SavingLoading : MonoBehaviour
{
    
    private string SavePath => $"{Application.persistentDataPath}/save.txt";

    // loads previous save from disk and then applies new changes overtop
    [ContextMenu("Save")]
    private void Save()
    {
        var state = LoadFile();
        CaptureState(state);
        SaveFile(state);
    }

    // loads previous save from disk and applies those values to relevent objects
    [ContextMenu("Load")]
    private void Load()
    {
        var state = LoadFile();
        RestoreState(state);
    }

    // writes save data to disk
    private void SaveFile(object state)
    {

        using (var stream = File.Open(SavePath, FileMode.Create))
        {
            var formatter = new BinaryFormatter();
            formatter.Serialize(stream, state);
        }
    }

    // reads save data from disk
    private Dictionary<string, object> LoadFile()
    {
        if (!File.Exists(SavePath))
        {
            return new Dictionary<string, object>();
        }

        using (var stream = File.Open(SavePath, FileMode.Open))
        {
            var formatter = new BinaryFormatter();
            stream.Position = 0;
            return (Dictionary<string, object>)formatter.Deserialize(stream);
        }
    }

    // finds every object that we want to save (denoted by the 'SaveableEntity' component being present on a GameObject)
    // and copies it's data into a dictionary
    private void CaptureState(Dictionary<string, object> state)
    {
        foreach (var saveable in FindObjectsByType<SaveableEntity>())
        {
            state[saveable.Id] = saveable.CaptureState();
        }
    }
    // finds every object that we have saved (denoted by the 'SaveableEntity' component being present on a GameObject)
    // and copies dictionary data onto the object
    private void RestoreState(Dictionary<string, object> state)
    {
        foreach(var saveable in FindObjectsByType<SaveableEntity>())
        {
            if (state.TryGetValue(saveable.Id, out object value))
            {
                saveable.RestoreState(value);
            }
        }
    }
}
