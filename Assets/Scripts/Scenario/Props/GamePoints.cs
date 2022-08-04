using NGarden.Main;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace NGarden.Scenario.Props
{
    public class GamePoints : MonoBehaviour
    {
        [SerializeField] private int points;

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (!collision.CompareTag("Player"))
            {
                return;
            }

            GameController.Instance.UpdatePoints(points);
            Destroy(gameObject);
        }
    }
}