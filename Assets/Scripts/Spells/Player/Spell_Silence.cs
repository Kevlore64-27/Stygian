using UnityEngine;

public class Spell_Silence : BaseSpell
{
    [Header("Silence")]
    [SerializeField] public int silencePower;
    [SerializeField] public float silenceDuration;

    private Vector3 gizmoDrawOri;
    private Vector3 gizmoDrawDir;

    protected override void Initialize()
    {
    }

    public override bool CastSpell(SpellBook castingParent, Vector3 cursorTarget, LayerMask collisionMask, string casterTag, Transform spellOrigin)
    {
        Debug.Log("Casting: " + spellName.ToString());

        Vector3 direction = (cursorTarget - spellOrigin.position).normalized;

        gizmoDrawOri = spellOrigin.position;
        gizmoDrawDir = direction;

        if (Physics.Raycast(spellOrigin.position, direction, out RaycastHit hit, range, collisionMask))
        {
            if (hit.collider.GetComponent<Enemy>() != null)
                hit.collider.GetComponent<Enemy>().StartCoroutine(hit.collider.GetComponent<Enemy>().BecomeSilenced(silencePower, silenceDuration));

            return true;
        }
        else return false;

    }

    private void OnDrawGizmos()
    {
        Debug.DrawRay(gizmoDrawOri, gizmoDrawDir * range, Color.yellow);
    }
}
