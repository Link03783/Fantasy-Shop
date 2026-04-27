using UnityEngine;




[CreateAssetMenu(menuName = "Character Effects/Instant Effects/Take Damage")]
public class TakeDamageEffect : InstantCharacterEffect
{
    [Header("Character Causing Damage")]
    public CharacterManager characterCausingDamage;

    [Header("Damage")]
    public float physicalDamage = 0; // can be further broken down to Blunt, Piercing, Slashing, Falling
    public float magicDamage = 0;
    public float fireDamage = 0;
    public float lightningDamage = 0;
    public float holyDamage = 0;
    public float iceDamage = 0;
    public float darkDamage = 0;

    [Header("Final Damage")]
    private int finalDamage = 0; // The damage the character takes after all calculations have been made.

    [Header("Poise")]
    public float poiseDamage = 0;
    public bool poiseIsBroken = false;

    //(TO DO) Build Ups

    [Header("Animations")]
    public bool playDamageAnimation = true;
    public bool manuallySelectDamageAnimation = false;
    public string damageAnimation;

    [Header("Sound FX")]
    public bool willPlayDamageSFX = true;
    public AudioClip elementalDamageSoundFX;

    [Header("Direction Damage Taken From")]
    public float angleHitFrom;
    public Vector3 contactPoint;

    public override void ProcessEffect(CharacterManager character)
    {
        base.ProcessEffect(character);

        if (character.isDead.Value) { return; }

        //Check for Invulnerable

        CalculateDamage(character);


    }
    private void CalculateDamage(CharacterManager character)
    {
        if(!character.IsOwner) { return; }

        if(characterCausingDamage != null)
        {

        }




        finalDamage = Mathf.RoundToInt(physicalDamage + magicDamage + fireDamage + lightningDamage + holyDamage + iceDamage + darkDamage);
        if(finalDamage <= 0)
        {
            finalDamage = 1;
        }

        character.characterNetworkManager.currentHealth.Value -= finalDamage;
    }
}
