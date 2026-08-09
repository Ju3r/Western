using UnityEngine;

public class WeaponAnimator : MonoBehaviour
{
    [SerializeField] private Animator _animator;

    private string _attackTriggerText = "Attack";
    private int _attackTrigger;

    private void Awake()
    {
        _attackTrigger = Animator.StringToHash(_attackTriggerText);
    }

    public void PlayAttackAnimation()
    {
        _animator.SetTrigger(_attackTrigger);
    }
}
