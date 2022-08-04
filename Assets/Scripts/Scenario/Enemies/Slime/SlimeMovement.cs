using NGarden.Utils;
using System.Collections;
using UnityEngine;

namespace NGarden.Scenario.Enemies
{
    public class SlimeMovement : EnemyMovement
    {
        private bool facingRight = false;
        private float facingValue = -1;

        [SerializeField] private float changeDirectionDelay;
        [SerializeField] private float hittingPlayerDelay;

        private void Update()
        {
            if (Lock || !WallAndCliftCheck())
            {
                return;
            }
            
            Movement();
        }

        private bool WallAndCliftCheck()
        {
            var boxBounds = controller.BoxCollider2D.bounds;

            Vector2 origin = new Vector2(boxBounds.center.x + ((boxBounds.extents.x + .1f) * facingValue), boxBounds.center.y);
            Vector2 size = new Vector2(.1f / 2, boxBounds.extents.x);

            var facingWall = DrawingRaycast2D.BoxCast(origin, size, Vector2.right * facingValue, .1f, groundLayer, Color.yellow, Color.red).collider;

            if (facingWall)
            {
                StartCoroutine(LockAndTurnAround());
                return false;
            }

            origin = new Vector2(boxBounds.center.x + (boxBounds.extents.x * facingValue / 2), boxBounds.center.y - boxBounds.extents.y - .1f);
            size = new Vector2(boxBounds.extents.x / 2, .1f);

            var groundDetected = DrawingRaycast2D.BoxCast(origin, size, Vector2.down, .1f, groundLayer, Color.red, Color.yellow).collider;

            if (!groundDetected)
            {
                StartCoroutine(LockAndTurnAround());
                return false;
            }

            return true;
        }

        private void Movement()
        {
            controller.EnemyAnimation.PlayIndependentAnimation("Enemy_Walk");
            controller.Rigidbody2D.velocity = new Vector2(speed * facingValue, 0);
        }

        private IEnumerator LockAndTurnAround()
        {
            Lock = true;
            controller.Rigidbody2D.velocity = Vector2.zero;
            controller.EnemyAnimation.PlayIndependentAnimation("Enemy_Idle");
            yield return new WaitForSeconds(changeDirectionDelay);
            
            facingRight = !facingRight;
            facingValue = facingRight ? 1 : -1;
            transform.eulerAngles = new Vector3(0, 90 + (90 * facingValue), 0);

            Lock = false;
        }
    }
}
