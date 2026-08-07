using UnityEngine;
using System.Collections.Generic;

public class SpellManager : MonoBehaviour
{
    static SpellManager instance;
    public static SpellManager Instance
    {
        get
        {
            if (instance == null) instance = FindAnyObjectByType<SpellManager>();
            return instance;
        }
    }
    public Dictionary<string, BaseSpell> spellLookup = new Dictionary<string, BaseSpell>();
    public Dictionary<BaseSpell, GameObject> spellPrefabs = new Dictionary<BaseSpell, GameObject>();
    [SerializeField] private List<GameObject> spellPrefabObjects;

    void Start()
    {
        foreach (GameObject obj in spellPrefabObjects)
        {
            spellPrefabs.Add(obj.GetComponent<BaseSpell>(), obj);
            spellLookup.Add(obj.GetComponent<BaseSpell>().spellName.ToString(), obj.GetComponent<BaseSpell>());
        }
    }

}
