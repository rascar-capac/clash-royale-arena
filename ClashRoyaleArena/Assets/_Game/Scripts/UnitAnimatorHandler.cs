using UnityEngine;
using UnityEngine.Events;

public class UnitAnimatorHandler : MonoBehaviour
{
    [SerializeField] private Animator _animator;

    public Animator Animator => _animator;

    public UnityEvent OnAttackEffectTriggered { get; } = new();

    public void TriggerAttackEffect()
    {
        OnAttackEffectTriggered.Invoke();
    }
}
