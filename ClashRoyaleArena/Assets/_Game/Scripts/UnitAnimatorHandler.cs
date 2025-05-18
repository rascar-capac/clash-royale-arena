using UnityEngine;

public class UnitAnimatorHandler : MonoBehaviour
{
    [SerializeField] private Animator _animator;
    [SerializeField] private AWeapon _weapon;

    private int _attackEffectTriggerCount;

    // called by AnimationEvent
    public void TriggerAttackEffect(int maxTriggerCount)
    {
        if (_attackEffectTriggerCount == maxTriggerCount)
        {
            return;
        }

        _attackEffectTriggerCount++;
        _weapon.TriggerEffect();
    }

    private void Weapon_OnAttackOnce(GameObject _)
    {
        _attackEffectTriggerCount = 0;
        _animator.SetTrigger("attackOnce");
    }

    private void Weapon_OnAttackStarted(GameObject _)
    {
        _attackEffectTriggerCount = 0;
        _animator.SetTrigger("startAttacking");
    }

    private void Weapon_OnAttackStopped(GameObject _)
    {
        _attackEffectTriggerCount = 0;
        _animator.SetTrigger("stopAttacking");
    }

    private void Awake()
    {
        _weapon.OnAttackOnce.AddListener(Weapon_OnAttackOnce);
        _weapon.OnAttackStarted.AddListener(Weapon_OnAttackStarted);
        _weapon.OnAttackStopped.AddListener(Weapon_OnAttackStopped);
    }
}
