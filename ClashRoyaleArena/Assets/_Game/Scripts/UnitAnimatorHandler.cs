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

    private void Weapon_OnAttackTriggered(GameObject _)
    {
        _attackEffectTriggerCount = 0;
        _animator.SetTrigger("triggerAttack");
    }

    private void Weapon_OnAttackStarted(GameObject _)
    {
        _attackEffectTriggerCount = 0;
        _animator.SetBool("attacking", true);
    }

    private void Weapon_OnAttackStopped(GameObject _)
    {
        _attackEffectTriggerCount = 0;
        _animator.SetBool("attacking", false);
    }

    private void Awake()
    {
        _weapon.OnAttackTriggered.AddListener(Weapon_OnAttackTriggered);
        _weapon.OnAttackStarted.AddListener(Weapon_OnAttackStarted);
        _weapon.OnAttackStopped.AddListener(Weapon_OnAttackStopped);
    }
}
