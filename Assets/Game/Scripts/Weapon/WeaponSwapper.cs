using System.Collections.Generic;
using UnityEngine;

public class WeaponSwapper : MonoBehaviour
{
    [SerializeField] private List<Weapon> _weapons;

    private int _currentIndex = 0;
    private int _startIndex = 0;

    public Weapon GetNextWeapon()
    {
        _currentIndex++;

        if (_currentIndex >= _weapons.Count)
            _currentIndex = 0;

        return _weapons[_currentIndex];
    }

    public bool TryGetWeapon(int index, out Weapon weapon)
    {
        weapon = null;

        if (index < _startIndex || index >= _weapons.Count)
            return false;

        weapon = _weapons[index];

        return true;
    }
}