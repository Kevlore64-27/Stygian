using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(SaveableEntity))]
public class Enemy_SpellBook : SpellBook
{
    
    #region Initialization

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

        foreach (BaseSpell spell in preparedSpells)
            spell.onCooldown = false;



        if(currentHeat > 0)
            heatDecayCoroutine = StartCoroutine(DecayHeat());
    }

    #endregion

    #region Spell Limitation
    public override bool CheckSilenced()
    {
        if (GetComponent<Enemy>() != null)
        {
            return GetComponent<Enemy>().isSilenced;
        }
        else
        {
            Debug.LogWarning(gameObject.name + " Failed to find Enemy Script while searching for silenced condition");
            return true;
        }

    }

    #endregion


    public override void CastSelectedSpell(Transform eyeTrans)
    {

        if (preparedSpells[currentSpellIndex] == null)
        {
            Debug.LogError("Selected spell does not exist");
            return;
        }
        if (CheckCooldown())
        {
            Debug.LogError("Selected spell is onCooldown");
            return;
        }
        if (CheckSilenced())
        {
            Debug.LogError("Attempting to cast while silenced!");
            return;
        }
        if (overHeat)
        {
            Debug.LogError("Attempting to cast while overheated!");
            return;
        }

        //cast a ray from camera through center of screen and return the position in worldspace that it hits
        Physics.Raycast(eyeTrans.position, eyeTrans.forward, out RaycastHit hit, maxTargetRange, spellCollisionLayers);

        if (hit.point == Vector3.zero)
        {
            Debug.LogError("Found no cursorTarget while attempting to cast " + preparedSpells[currentSpellIndex].spellName);
            preparedSpells[currentSpellIndex].cooldownCoroutine = StartCoroutine(preparedSpells[currentSpellIndex].SpellCooldown());
            return;
        }

        //find the relevant spell prefab and create a copy of it
        GameObject spellOBJ = Instantiate(SpellManager.Instance.spellPrefabs[preparedSpells[currentSpellIndex]]);
        spellOBJ.GetComponent<BaseSpell>().enabled = true;
        spellOBJ.transform.SetParent(SpellManager.Instance.transform);

        if (spellOBJ.GetComponent<BaseSpell>().CastSpell(this, hit.point, spellCollisionLayers, casterTag, spellOrigin))
        {
            //ensure that the spell gets destroyed at some point
            Destroy(spellOBJ, spellOBJ.GetComponent<BaseSpell>().lifetime);

            //start a cooldown on the spell that was cast
            preparedSpells[currentSpellIndex].cooldownCoroutine = StartCoroutine(preparedSpells[currentSpellIndex].SpellCooldown());

            StartCoroutine(UpdateHeat(preparedSpells[currentSpellIndex].heatCost));

        }
        else
        {
            Destroy(spellOBJ);
            Debug.LogWarning("Failed to cast " + preparedSpells[currentSpellIndex].spellName);
        }

    }

    #region Heat

    IEnumerator UpdateHeat(float heatToAdd)
    {
        if(heatDecayCoroutine != null)
            StopCoroutine(heatDecayCoroutine);
        
        //ensure that the system doesnt break if we try to add a negative value
            //for example, if a spell fails after being cast and we want to refund the heat
        currentHeat += Mathf.Max(currentHeat + heatToAdd, 0);

        heatMeter.transform.localScale = new Vector3(1, currentHeat / maxHeat, 1);

        if (currentHeat > maxHeat)
        {
            Debug.LogWarning("Exceeding Maximumn Heat!");
            overHeat = true;
        }

        heatDecayCoroutine = StartCoroutine(DecayHeat());

        yield return null;
    }

    IEnumerator DecayHeat()
    {
        yield return new WaitForSeconds(heatRegenDelay);

        Vector3 maxScale = heatMeter.transform.localScale;
        Vector3 minScale = new Vector3(1f, 0f, 1f);

        float elapsed = 0f;
        float duration = currentHeat / heatRegenRate;

        while (currentHeat > 0)
        {
            //alter the UI element according to a curve chosen in the editor
            elapsed += Time.deltaTime;
            float percent = elapsed / duration;
            float curvePercent = easeCurve.Evaluate(percent);
            heatMeter.transform.localScale = Vector3.Lerp(maxScale, minScale, curvePercent);

            //change the caster's actual heat, minimum of 0
            currentHeat -= heatRegenRate * Time.deltaTime;
            currentHeat = Mathf.Max(0, currentHeat);

            //dont allow player to cast any new spells while currentHeat remains above 0 following overheat
            if (overHeat)
            {
                if (currentHeat <= 0)
                    overHeat = false;
                else
                    overHeat = true;
            }

            yield return null;
        }
    }

    #endregion

    #region Saving
    public override object CaptureState()
    {
        return new SaveData
        {
            currentHeat_Save = currentHeat,
            maxHeat_Save = maxHeat,

            currentSpellIndex_Save = currentSpellIndex,
            knownSpells_Save = knownSpells,
            preparedSpells_Save = preparedSpells
        };
    }

    public override void RestoreState(object state)
    {
        var saveData = (SaveData)state;

        currentHeat = saveData.currentSpellIndex_Save;
        maxHeat = saveData.maxHeat_Save;

        currentSpellIndex = saveData.currentSpellIndex_Save;
        knownSpells = saveData.knownSpells_Save;
        preparedSpells = saveData.preparedSpells_Save;
    }

    [Serializable]
    struct SaveData
    {
        public float currentHeat_Save;
        public float maxHeat_Save;

        public bool silenced_Save;

        public int currentSpellIndex_Save;
        public List<BaseSpell> knownSpells_Save;
        public List<BaseSpell> preparedSpells_Save;
    }
    #endregion
    
}
