using UnityEngine;

public class UnitAnimatorHandler : MonoBehaviour
{
    [SerializeField] private Animator _animator;
    [SerializeField] private AWeapon _weapon;

    // called by AnimationEvent
    public void TriggerAttackEffect()
    {
        _weapon.TriggerEffect();
    }

    private void Weapon_OnAttackOnce()
    {
        _animator.SetTrigger("attackOnce");
    }

    private void Weapon_OnAttackStarted()
    {
        _animator.SetBool("attacking", true);
    }

    private void Weapon_OnAttackStopped()
    {
        _animator.SetBool("attacking", false);
    }

    private void Awake()
    {
        _weapon.OnAttackOnce.AddListener(Weapon_OnAttackOnce);
        _weapon.OnAttackStarted.AddListener(Weapon_OnAttackStarted);
        _weapon.OnAttackStopped.AddListener(Weapon_OnAttackStopped);

    }
}
