using UnityEngine;

public class Smasher : AWeapon
{
    public override void TriggerEffect()
    {
        if (!_isAttacking)
        {
            return;
        }

        _onEffectTriggered.Invoke();
    }
}
