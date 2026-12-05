using UnityEngine;

public class PlanetPull : MonoBehaviour
{
    [SerializeField] GameObject player;

    GameObject forceField;

    void Start()
    {
        forceField = transform.Find("Force").gameObject;
    }

    void Update()
    {
        float dx = player.transform.position.x - transform.position.x;
        float dy = player.transform.position.y - transform.position.y;
        float dist = PhysicsMath.Pythagorean(dx, dy);

        if (dist <= 7 * forceField.transform.localScale.x)
        {
            Rigidbody2D playerRigid = player.GetComponent<Rigidbody2D>();

            Vector2 direction = new Vector2(-dx / dist, -dy / dist);
            float gravity = 24 / (dist * dist);
            playerRigid.AddForce(direction * gravity);
        }
    }
}
