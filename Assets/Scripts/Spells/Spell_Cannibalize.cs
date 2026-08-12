using Unity.VisualScripting;
using UnityEngine;

public class Spell_Cannibalize : BaseSpell
{
    [Header("Cannibalize")]
    [SerializeField] float healthGainModifier = 1f;
    [SerializeField] LayerMask allowedCorpseMask;

    protected override void Initialize()
    {
    }

    public override bool CastSpell(SpellBook castingParent, Vector3 cursorTarget, LayerMask collisionMask, string casterTag, Transform spellOrigin)
    {
        Debug.Log("Casting: " + spellName.ToString());

        

        Vector3 direction = (cursorTarget - spellOrigin.position).normalized;
        if (Physics.Raycast(spellOrigin.position, direction, out RaycastHit hit, range, allowedCorpseMask))
        {
            Enemy targetScript = hit.collider.GetComponent<Enemy>();

            if (targetScript != null && targetScript.isDesicated == false)
            {
                Debug.Log(spellName.ToString() + " has hit " + targetScript.name);
                if (castingParent.GetComponent<PlayerController>().RegainHealth(targetScript.rank * healthGainModifier))
                {
                    targetScript.isDesicated = true;
                    return true;
                }
            }
        }
        return false;
    }
}

///enemies may be able to cast this on cultist or monster types
///this includes friendlies. we can reuse this spell for if a monster eats a cultist or monster
/*
else 
{
    if (hit.collider.GetComponent<MonsterAI>() != null && hit.collider.gameObject != castingParent.gameObject)
        castingParent.GetComponent<Enemy>().RegainHealth(hit.collider.GetComponent<MonsterAI>().rank * healthGainModifier);
    else if (hit.collider.GetComponent<CultistAI>() != null && hit.collider.gameObject != castingParent.gameObject)
        castingParent.GetComponent<Enemy>().RegainHealth(hit.collider.GetComponent<CultistAI>().rank * healthGainModifier);
}
*/
            