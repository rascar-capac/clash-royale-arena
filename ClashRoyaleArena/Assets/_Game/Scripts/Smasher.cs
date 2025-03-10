using UnityEngine;

public class Smasher : AWeapon
{
    protected override void DoAttack()
    {

        _onAttack.Invoke();
    }
}
