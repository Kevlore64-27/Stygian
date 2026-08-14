using UnityEngine;

public class Spell_Enlighten : BaseSpell
{
    public override bool CastSpell(SpellBook castingParent, Vector3 cursorTarget, LayerMask collisionMask, string casterTag, Transform spellOrigin)
    {
        Debug.Log("Casting: " + spellName.ToString());
        return true;
    }

    protected override void Initialize()
    {
        throw new System.NotImplementedException();
    }
}
