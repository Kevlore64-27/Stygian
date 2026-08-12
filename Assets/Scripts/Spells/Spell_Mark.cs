using UnityEngine;

public class Spell_Mark : BaseSpell
{

    [Header("Mark")]
    [SerializeField] public int markPower;
    [SerializeField] public float markDuration;

    private Vector3 gizmoDrawOri;
    private Vector3 gizmoDrawDir;

    //occurs once, immediately after the cast button is pressed
    protected override void Initialize()
    {
        //Debug.Log("Initializing: " + spellName.ToString());
    }

    //occurs once, shortly after initialize
    public override bool CastSpell(SpellBook castingParent, Vector3 cursorTarget, LayerMask collisionMask, string casterTag, Transform spellOrigin)
    {
        //Debug.Log("Casting: " + spellName.ToString());
        Vector3 direction = (cursorTarget - spellOrigin.position).normalized;

        gizmoDrawOri = spellOrigin.position;
        gizmoDrawDir = direction;

        if (Physics.Raycast(spellOrigin.position, direction, out RaycastHit hit, range, collisionMask))
        {
            Debug.Log(spellName.ToString() + " has hit: " + hit.collider.name);

            //we hit something.
            //if this is cast by an enemy, it should only hit players
            //if this is cast by the player, it should only hit enemies

            if (hit.collider.GetComponent<Enemy>() != null)
                hit.collider.GetComponent<Enemy>().StartCoroutine(hit.collider.GetComponent<Enemy>().BecomeMarked(markPower, markDuration));
            else if (hit.collider.GetComponent<PlayerController>() != null)
                hit.collider.GetComponent<PlayerController>().StartCoroutine(hit.collider.GetComponent<PlayerController>().BecomeMarked(markPower, markDuration));
        }
        return true;
    }

    private void OnDrawGizmos()
    {
        Debug.DrawRay(gizmoDrawOri, gizmoDrawDir * range, Color.orangeRed);
    }
}
