using UnityEngine;

public class TurretLogic : MonoBehaviour
{
    [SerializeField] GameObject player, lazerObject;

    GameObject targetFire;

    float fireTimer = 0.0f;

    void Start()
    {
        targetFire = transform.Find("ShootPoint").gameObject;
    }

    void FixedUpdate()
    {

        if (player != null)
        {
            float facingRad = transform.eulerAngles.z * Mathf.Deg2Rad;
            Vector2 facing = new Vector2(PhysicsMath.Cos(facingRad), PhysicsMath.Sin(facingRad));

            float dx = player.transform.position.x - transform.position.x;
            float dy = player.transform.position.y - transform.position.y;
            float dist = PhysicsMath.Pythagorean(dx, dy);

            float dot = PhysicsMath.DotProduct(facing, new Vector2(dx, dy));

            bool inSight = false;
            if ((dot / dist) >= 0.96f && dist < 7.6f)
                inSight = true;

            if (inSight)
            {
                Quaternion angle = PhysicsMath.PointDirection(transform.position, player.transform.position);
                transform.rotation = angle;

                fireTimer += Time.deltaTime;
                if (fireTimer >= 0.3f)
                {
                    Instantiate(lazerObject, targetFire.transform.position, PhysicsMath.PointDirection(targetFire.transform.position, player.transform.position));
                    fireTimer = 0.0f;
                }
            }
        }
    }
}
