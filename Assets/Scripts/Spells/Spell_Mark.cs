using UnityEngine;

public class Spell_Mark : BaseSpell
{
    //occurs once, immediately after the cast button is pressed
    protected override void Initialize()
    {
        Debug.Log("Initializing: " + spellName.ToString());
    }

    //occurs once, shortly after initialize
    public override void CastSpell(Vector3 cursorTarget, string casterTag, Transform spellOrigin)
    {
        Debug.Log("Casting: " + spellName.ToString());


    }

}
