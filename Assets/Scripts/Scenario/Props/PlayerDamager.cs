using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace NGarden.Scenario.Props
{
    public class PlayerDamager : MonoBehaviour
    {
        [SerializeField] private float damage;

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (!collision.CompareTag("Player"))
            {
                return;
            }

            collision.TryGetComponent(out IHittable playerHit);
            playerHit.ReceiveHit(damage);
        }
    }
}
