public class Smasher : AWeapon
{
    public override void TriggerEffect()
    {
        if (!_isAttacking)
        {
            return;
        }

        //plan alternative with collider for AOEs
        if (_target == null)
        {
            return;
        }

        if (!_target.TryGetComponent(out Health targetHealth))
        {
            return;
        }

        targetHealth.Hurt(_attackDamage);

        _onEffectTriggered.Invoke();
    }
}
