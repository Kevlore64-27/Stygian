using System.Collections;
using UnityEngine;

public class BaseSpell : MonoBehaviour
{
    public enum eSpellType
    {
        Damage,
        Mark,
        Stun,
        Silence,
        Cannibalize,
        NoiseMaker,
        Enlighten,
        Muffle,
        Blink
    }

    [SerializeField] public eSpellType spellName;
    [SerializeField] public Sprite spellImage;
    [SerializeField] public float heatCost;
    [SerializeField] public bool hasWindUp = false;
    [SerializeField] public float windUpTime;
    [SerializeField] public bool onCooldown = false;
    [SerializeField] public float cooldownTime = 1f;
    [SerializeField] public float lifetime;
    [SerializeField] public float range;

    public Coroutine cooldownCoroutine;

    private void Awake()
    {
        Initialize();
    }

    protected virtual void Initialize(){}

    public virtual bool CastSpell(SpellBook castingParent, Vector3 cursorTarget,LayerMask collisionLayers, string casterTag = null, Transform spellOrigin = null) { return true; }

    public IEnumerator SpellCooldown()
    {
        Debug.Log("Cooldown period for " + spellName.ToString() + " has begun");
        onCooldown = true;
        yield return new WaitForSeconds(cooldownTime);
        onCooldown = false;
        StopCoroutine(cooldownCoroutine);
        Debug.Log("Cooldown period for "+ spellName.ToString() + " has passed");
        cooldownCoroutine = null;
    }
}
