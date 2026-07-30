using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SpellBook : MonoBehaviour, ISaveable
{
    [Header("Spell List")]
    [SerializeField] public List<BaseSpell> knownSpells;
    [SerializeField] public List<BaseSpell> preparedSpells;



    [Header("References")]
    [SerializeField] private Image currentSpellImage;
    [SerializeField] public Transform spellOrigin;
    [SerializeField] public LayerMask spellCollisionLayers;
    [SerializeField] public float maxTargetRange = 100;

    [HideInInspector] public int currentSpellIndex;
    [HideInInspector] public string casterTag;


    private void Awake()
    {
        Initialize();
    }

    private void Initialize()
    {
        casterTag = gameObject.tag;
        currentSpellIndex = 0;
        try
        { 
            currentSpellImage.sprite = preparedSpells[currentSpellIndex].spellImage;
        }
        catch { }
    }

    public bool CheckCooldown()
    {
        return preparedSpells[currentSpellIndex].onCooldown;
    }

    public void SelectPreviousSpell()
    {
        currentSpellIndex = Mathf.Clamp(currentSpellIndex - 1, 0, preparedSpells.Count - 1);

        if (preparedSpells[currentSpellIndex] != null)
        {
            currentSpellImage.sprite = preparedSpells[currentSpellIndex].spellImage;
        }
        else
            Debug.LogError("Cannot perform Previous Spell Selection: Selected spell does not exist");
    }

    public void SelectNextSpell()
    {
        currentSpellIndex = Mathf.Clamp(currentSpellIndex + 1, 0, preparedSpells.Count - 1);

        if (preparedSpells[currentSpellIndex] != null)
        {
            currentSpellImage.sprite = preparedSpells[currentSpellIndex].spellImage;
        }
        else
            Debug.LogError("Cannot perform Previous Spell Selection: Selected spell does not exist");
    }

    public void CastSelectedSpell(Transform camTrans)
    {

        if (preparedSpells[currentSpellIndex] == null)
        {
            Debug.LogError("Selected spell does not exist");
            return;
        }
        if (preparedSpells[currentSpellIndex].onCooldown)
        {
            Debug.LogError("Selected spell is onCooldown");
            return;
        }

            //cast a ray from camera through center of screen and return the position in worldspace that it hits
            RaycastHit hit;
            Physics.Raycast(camTrans.position, camTrans.forward, out hit, maxTargetRange, spellCollisionLayers);
        //preparedSpells[currentSpellIndex].CastSpell(hit.point, casterTag, spellOrigin);

        //find the relevant spell prefab and create a copy of it
        Instantiate(SpellManager.Instance.spellPrefabs[preparedSpells[currentSpellIndex]]).GetComponent<BaseSpell>().enabled = true;
        preparedSpells[currentSpellIndex].cooldownCoroutine = StartCoroutine(preparedSpells[currentSpellIndex].SpellCooldown());
    }

    #region Saving
    public object CaptureState()
    {
        return new SaveData
        {
            knownSpells_Save = knownSpells,
            preparedSpells_Save = preparedSpells
        };
    }

    public void RestoreState(object state)
    {
        var saveData = (SaveData)state;

        currentSpellIndex = saveData.currentSpellIndex_Save;
        knownSpells = saveData.knownSpells_Save;
        preparedSpells = saveData.preparedSpells_Save;
    }

    [Serializable]
    struct SaveData
    {
        public int currentSpellIndex_Save;
        public List<BaseSpell> knownSpells_Save;
        public List<BaseSpell> preparedSpells_Save;
    }
    #endregion
}
