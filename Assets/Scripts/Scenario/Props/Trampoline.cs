using NGarden.Audio;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace NGarden.Scenario.Props
{
    public class Trampoline : MonoBehaviour
    {
        [SerializeField] private float trampolineForce;

        private Animator animator;

        private void Awake()
        {
            TryGetComponent(out animator);
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (!collision.CompareTag("Player"))
            {
                return;
            }

            collision.TryGetComponent(out Rigidbody2D playerRigidbody);

            if (playerRigidbody.velocity.y > -.1f)
            {
                return;
            }

            animator.Play("Trampoline_Activation");
            AudioManager.instance.PlaySFX("Trampoline");
            playerRigidbody.velocity = new Vector2(playerRigidbody.velocity.x, 0);
            playerRigidbody.AddForce(Vector2.up * trampolineForce, ForceMode2D.Impulse);
        }
    }
}