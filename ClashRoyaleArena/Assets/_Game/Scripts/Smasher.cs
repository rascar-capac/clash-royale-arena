using UnityEngine;

public class Smasher : AWeapon
{
    public override void TriggerEffect()
    {

        _onEffectTriggered.Invoke();
    }
}
