using UnityEngine;
using UnityEngine.AI;

public class Spell_Blink : BaseSpell
{
    [Header("Blink")]
    [SerializeField] private float playerHeightOffset = 1f;
    [SerializeField] private float searchDist = 1f;
    [SerializeField] private float maxHeightDifference = 2f;

    private Vector3 gizmoDrawPos;
    protected override void Initialize()
    {
        Debug.Log("Initializing: " + spellName.ToString());
        //playerHeightOffset = 1f; 
    }

    public override bool CastSpell(SpellBook castingParent, Vector3 cursorTarget, LayerMask collisionMask, string casterTag, Transform spellOrigin)
    {
        Debug.Log("Casting: " + spellName.ToString()); 
        
        Vector3 direction = (cursorTarget - spellOrigin.position).normalized;

        if (Physics.Raycast(spellOrigin.position, direction, out RaycastHit hit, range, collisionMask))
        {
            NavMesh.SamplePosition(hit.point, out NavMeshHit navHit, searchDist, NavMesh.AllAreas);
            float heightDiff = Mathf.Abs(navHit.position.y - PlayerController.Instance.transform.position.y);

            if (navHit.position == Vector3.positiveInfinity || heightDiff > maxHeightDifference)
            {
                Debug.LogWarning("Attempted blink location is invalid. aborting and refunding heat");
                return false;
            }

            Debug.Log(spellName.ToString() + " has hit: " + hit.collider.name + "\nPosition: " + hit.point);
            PlayerController.Instance.characterController.enabled = false;
            PlayerController.Instance.gameObject.transform.position = new Vector3(navHit.position.x, navHit.position.y + playerHeightOffset, navHit.position.z);
            PlayerController.Instance.characterController.enabled = true;

            gizmoDrawPos = navHit.position;
            return true;
        }
        else return false;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.pink;
        Gizmos.DrawWireSphere(gizmoDrawPos, 1f);
    }
}
