using UnityEngine;
using UnityEngine.Events;

public abstract class AShooter : MonoBehaviour
{
    [SerializeField] protected ParticleSystem _muzzleFlash;
    [SerializeField] private bool _autoShoots;
    [Tooltip("Put 0 here to only shoot once when triggered.")]
    [SerializeField] private float _shootingPeriod = 0f;

    [SerializeField] protected UnityEvent _onShot = new();

    private float _shootingTimer;
    private bool _isShooting;

    public UnityEvent OnShot => _onShot;

    public void ShootOnce()
    {
        Shoot();
    }

    public void Play()
    {
        if (_shootingPeriod == 0f)
        {
            Shoot();
        }
        else
        {
            _isShooting = true;
        }
    }

    public void Stop()
    {
        _isShooting = false;
    }

    private void CheckShooting()
    {
        _shootingTimer -= Time.deltaTime;

        if (!_isShooting)
        {
            _shootingTimer = Mathf.Max(0f, _shootingTimer);

            return;
        }

        while (_shootingTimer < 0f)
        {
            Shoot();
            _shootingTimer += _shootingPeriod;
        }
    }

    protected virtual void Shoot()
    {
        if (_muzzleFlash != null)
        {
            _muzzleFlash.Play();
        }
    }

    protected virtual void Awake()
    {
        if (_autoShoots)
        {
            Play();
        }
    }

    private void Update()
    {
        CheckShooting();
    }
}
