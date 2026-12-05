using System.Threading;
using UnityEngine;

public class SpaceCamera : MonoBehaviour
{
    [SerializeField] GameObject player;

    void Start()
    {
        if (player != null)
        {
            LerpToPlayer(1);
        }
    }

    void FixedUpdate()
    {
        if (player != null)
        {
            LerpToPlayer(8f * Time.deltaTime);
        }
    }

    void LerpToPlayer(float amount)
    {
        Vector2 targetPosition = player.transform.position;
        Vector2 lerped = PhysicsMath.Lerp(transform.position, targetPosition, amount);
        transform.position = new Vector3(lerped.x, lerped.y, transform.position.z);
    }
}
