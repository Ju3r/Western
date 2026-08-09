using UnityEngine;

[RequireComponent (typeof(WeaponAnimator))]
public abstract class Weapon : MonoBehaviour
{
    [SerializeField] protected float _damage;

    private WeaponAnimator _animator;

    private void Awake()
    {
        _animator = GetComponent<WeaponAnimator> ();
    }

    public virtual void Attack()
    {
        PlayAttackAnimation();
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }

    private void PlayAttackAnimation()
    {
        _animator.PlayAttackAnimation();
    }
}