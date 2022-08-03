using UnityEngine;

namespace NGarden.Scenario.Enemies
{
    public class EnemyHealth : MonoBehaviour, IHittable
    {
        public EnemyController controller { get; set; }
        public bool Lock { get; set; }

        [SerializeField] protected float health;

        protected float currentHealth;

        private void Awake()
        {
            currentHealth = health;
        }

        public void ReceiveHit(float damage)
        {
            if (Lock)
            {
                return;
            }

            currentHealth = Mathf.Max(currentHealth - damage, 0);
            controller.NotifyDamageReceived(currentHealth == 0);
        }
    }
}
