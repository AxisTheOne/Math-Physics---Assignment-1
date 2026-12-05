using UnityEngine;

public class LazerMovement : MonoBehaviour
{
    [SerializeField] float lazerSpeed = 3.0f;

    float interval = 0.0f;

    void Start()
    {
        interval = Time.time;
    }

    void FixedUpdate()
    {
        PhysicsMath.Translate(transform, Vector3.right * lazerSpeed * Time.deltaTime);

        if (Time.time >= interval + 4.0f)
        {
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(gameObject);
    }
}
