using UnityEngine;

namespace NGarden.Scenario.Enemies
{
    public class EnemyMovement : MonoBehaviour
    {
        public EnemyController controller { get; set; }

        [SerializeField] protected float speed;
        [SerializeField] protected LayerMask groundLayer;

        public bool Lock { get; set; }
    }
}
