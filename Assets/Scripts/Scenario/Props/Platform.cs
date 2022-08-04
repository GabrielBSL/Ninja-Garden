using UnityEngine;

namespace NGarden.Scenario.Props
{
    public class Platform : MonoBehaviour
    {
        protected void OnCollisionEnter2D(Collision2D collision)
        {
            if (!collision.collider.CompareTag("Player"))
            {
                return;
            }
           
            collision.collider.TryGetComponent(out Rigidbody2D playerRigidbody2D);
            if (playerRigidbody2D.velocity.y > 0)
            {
                return;
            }

            collision.collider.transform.parent = transform;
            StartCollisionAction();
        }

        protected void OnCollisionExit2D(Collision2D collision)
        {
            if (!collision.collider.CompareTag("Player"))
            {
                return;
            }

            collision.collider.transform.parent = null;
        }

        protected virtual void StartCollisionAction()
        {

        }
    }
}
