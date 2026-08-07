using Unity.VisualScripting;
using UnityEngine;

public class Spell_Damage : BaseSpell
{
    [Header("Damage Dealer")]
    [Serialize] public float damage;

    private Vector3 gizmoDrawOri;
    private Vector3 gizmoDrawDir;

    protected override void Initialize()
    {
        //Debug.Log("Initializing: " + spellName.ToString());
    }

    public override void CastSpell(Vector3 cursorTarget, LayerMask collisionMask, string casterTag, Transform spellOrigin)
    {
        //Debug.Log("Casting: " + spellName.ToString());
        Vector3 direction = (cursorTarget - spellOrigin.position).normalized;

        gizmoDrawOri = spellOrigin.position;
        gizmoDrawDir = direction;

        RaycastHit hit;
        Physics.Raycast(spellOrigin.position, direction, out hit, range, collisionMask);
        if (hit.collider.GetComponent<Enemy>() != null)
        {
            Debug.Log(spellName.ToString() + " has hit: " + hit.collider.name);
            //we hit an enemy
            if (hit.collider.GetComponent<Enemy>().isMarked || hit.collider.GetComponent<Enemy>().markResist == -1)
                hit.collider.GetComponent<Enemy>().TakeDamage(damage);
        }
    }
    private void OnDrawGizmos()
    {
        Debug.DrawRay(gizmoDrawOri, gizmoDrawDir * range, Color.green);
    }
}
