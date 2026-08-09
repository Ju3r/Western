using UnityEngine;

public class Attacker : MonoBehaviour
{
    private Weapon _currentWeapon;

    public void SetWeapon(Weapon weapon)
    {
        if (_currentWeapon != null)
            _currentWeapon.Hide();

        _currentWeapon = weapon;

        if (_currentWeapon != null)
            _currentWeapon.Show();
    }

    public virtual void Attack()
    {
        if (_currentWeapon == null)
            return;

        _currentWeapon.Attack();
    }
}