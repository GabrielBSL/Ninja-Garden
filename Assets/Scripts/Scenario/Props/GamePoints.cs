using NGarden.Audio;
using NGarden.Main;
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
            AudioManager.instance.PlaySFX("Collectable");
            Destroy(gameObject);
        }
    }
}