using UnityEngine;

namespace NGarden.Scenario.Enemies
{
    public class EnemyAttack : MonoBehaviour
    {
        public bool Lock { get; set; }

        [SerializeField] protected float damage;

        private IHittable playerHit;

        private void OnCollisionStay2D(Collision2D collision)
        {
            if (Lock)
            {
                return;
            }

            if (collision.collider.CompareTag("Player"))
            {
                if(playerHit == null)
                {
                    collision.collider.TryGetComponent(out playerHit);
                }

                playerHit.ReceiveHit(damage);
            }
        }
    }
}
