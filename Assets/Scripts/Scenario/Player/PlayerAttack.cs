using NGarden.Utils;
using UnityEngine;

namespace NGarden.Scenario.Player
{
    public class PlayerAttack : MonoBehaviour
    {
        public PlayerController controller { get; set; }

        [SerializeField] private float attackDamage;
        [SerializeField] private Transform hitBoxTransform;
        [SerializeField] private Vector2 boxSize;
        [SerializeField] private LayerMask enemyLayerMask;

        //Animation Call
        public void SpawnAttackHitBox()
        {
            var enemiesHitted = DrawingRaycast2D.BoxCastAll(hitBoxTransform.position, boxSize, Vector2.right, .1f, enemyLayerMask, Color.green, Color.red, .5f);

            for (int i = 0; i < enemiesHitted.Length; i++)
            {
                if (enemiesHitted[i].collider.TryGetComponent(out IHittable hittable))
                {
                    hittable.ReceiveHit(attackDamage);
                }
            }
        }
    }
}