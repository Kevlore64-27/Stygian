using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public enum EHeardSoundCategory
{
    FootStep,
    Jump,
    Distraction,
    Roar,
    DeathRattle,
    Magic
}

public class AISensorManager : MonoBehaviour
{
    private static AISensorManager instance;
    public static AISensorManager Instance
    {
        get
        {
            if (instance == null) instance = FindAnyObjectByType<AISensorManager>();
            return instance;
        }
    }

    public List<AudioSensor> AllSensors /*{ get; private set; }*/ = new List<AudioSensor>();

    void Awake()
    {
        Initialize();
    }

    private void Initialize() 
    { 
    }

    public void Register(AudioSensor sensor)
    {
        AllSensors.Add(sensor);
    }

    public void Unregister(AudioSensor sensor)
    {
        AllSensors.Remove(sensor);
    }

    public void OnSoundEmitted(GameObject source, Vector3 location, EHeardSoundCategory category, float intensity)
    {
        foreach (var sensor in AllSensors)
        {
            sensor.OnHeardSound(source, location, category, intensity);
        }
    }
}
