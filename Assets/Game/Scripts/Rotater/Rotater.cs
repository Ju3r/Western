using UnityEngine;

public class Rotater : MonoBehaviour
{
    [SerializeField] private float _sensitivity = 200f;
    [SerializeField] private float _lookAtSpeed = 10f;

    public void Rotate(float delta)
    {
        float amount = delta * _sensitivity * Time.deltaTime;
        transform.Rotate(Vector3.up * amount);
    }

    public void RotateTowards(Vector3 targetPosition)
    {
        Vector3 direction = targetPosition - transform.position;
        direction.y = 0f;

        if (direction == Vector3.zero)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _lookAtSpeed * Time.deltaTime);
    }
}