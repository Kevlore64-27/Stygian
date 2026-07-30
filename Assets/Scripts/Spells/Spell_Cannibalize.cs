using UnityEngine;

public class Spell_Cannibalize: BaseSpell
{
    public override void CastSpell(Vector3 cursorTarget, string casterTag, Transform spellOrigin)
    {
        Debug.Log("Casting: " + spellName.ToString());
    }

    protected override void Initialize()
    {
        throw new System.NotImplementedException();
    }
}
