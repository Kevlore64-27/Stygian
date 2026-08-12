using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class Spell_NoiseMaker : BaseSpell
{
    [Header("Distraction")]
    [SerializeField] public float distractionVolume;

    private Vector3 gizmoDrawPos;
    protected override void Initialize()
    {
        //Debug.Log("Initializing: " + spellName.ToString());
    }

    public override bool CastSpell(SpellBook castingParent, Vector3 cursorTarget, LayerMask collisionMask, string casterTag, Transform spellOrigin)
    {
        Debug.Log("Casting: " + spellName.ToString()); 

        Vector3 direction = (cursorTarget - spellOrigin.position).normalized;

        if (Physics.Raycast(spellOrigin.position, direction, out RaycastHit hit, range, collisionMask))
        {
            Debug.Log(spellName.ToString() + " has hit: " + hit.collider.name);
            AISensorManager.Instance.OnSoundEmitted(gameObject, hit.point, EHeardSoundCategory.Distraction, distractionVolume);
            
            gizmoDrawPos = hit.point;

        }
        return true;
    }


    void OnDrawGizmos()
    {
        Gizmos.color = Color.purple;
        Gizmos.DrawWireSphere(gizmoDrawPos, 1f);
    }
}
