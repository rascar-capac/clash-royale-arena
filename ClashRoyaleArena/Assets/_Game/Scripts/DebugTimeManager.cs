using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.InputSystem.InputAction;

public class DebugTimeManager : MonoBehaviour
{
    [SerializeField] private InputActionReference _speedUpInput;
    [SerializeField] private InputActionReference _slowDownInput;
    [SerializeField] private InputActionReference _resetInput;
    [SerializeField] private float _multiplier;

    private void SpeedUpInput_Performed(CallbackContext _)
    {
        Time.timeScale *= _multiplier;
    }

    private void SlowDownInput_Performed(CallbackContext _)
    {
        Time.timeScale /= _multiplier;
    }

    private void ResetSpeed_Performed(CallbackContext _)
    {
        Time.timeScale = 1f;
    }

    private void Awake()
    {
        _speedUpInput.action.performed += SpeedUpInput_Performed;
        _slowDownInput.action.performed += SlowDownInput_Performed;
        _resetInput.action.performed += ResetSpeed_Performed;
    }
}
