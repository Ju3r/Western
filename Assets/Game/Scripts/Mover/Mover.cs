using UnityEngine;

public class Mover : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 5f;

    public void Move(Vector3 localDirection)
    {
        Vector3 worldDirection = transform.TransformDirection(localDirection);
        transform.position += worldDirection * _moveSpeed * Time.deltaTime;
    }
}