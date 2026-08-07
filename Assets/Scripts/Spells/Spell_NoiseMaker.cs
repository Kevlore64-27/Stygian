using UnityEngine;

public class Spell_NoiseMaker : BaseSpell
{
    public override void CastSpell(Vector3 cursorTarget, LayerMask collisionMask, string casterTag, Transform spellOrigin)
    {
        Debug.Log("Casting: " + spellName.ToString());
    }

    protected override void Initialize()
    {
        throw new System.NotImplementedException();
    }
}
