using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace NGarden.Scenario.Props
{
    public class FallingPlatform : Platform
    {
        [SerializeField] private float timeToFallAfterCollision;
        [SerializeField] private float blinkingFrequence;
        [SerializeField] private float fastBlinkingFrequence;

        private TargetJoint2D targetJoint2D;
        private BoxCollider2D boxCollider2D;
        private SpriteRenderer spriteRenderer;

        private bool collidedWithPlayer;

        private void Awake()
        {
            TryGetComponent(out targetJoint2D);
            TryGetComponent(out boxCollider2D);
            TryGetComponent(out spriteRenderer);
        }

        protected override void StartCollisionAction()
        {
            if (collidedWithPlayer)
            {
                return;
            }

            collidedWithPlayer = true;
            StartCoroutine(FallingSequence());
        }

        private IEnumerator FallingSequence()
        {
            float timePassed = 0;
            bool alteredColor = false;

            while(timePassed < timeToFallAfterCollision / 2)
            {
                spriteRenderer.color = alteredColor ? Color.white : Color.red;

                yield return new WaitForSeconds(blinkingFrequence);
                timePassed += blinkingFrequence;
                alteredColor = !alteredColor;
            }

            while (timePassed < timeToFallAfterCollision)
            {
                spriteRenderer.color = alteredColor ? Color.white : Color.red;

                yield return new WaitForSeconds(fastBlinkingFrequence);
                timePassed += fastBlinkingFrequence;
                alteredColor = !alteredColor;
            }

            spriteRenderer.color = Color.white;

            targetJoint2D.enabled = false;
            boxCollider2D.enabled = false;

            Destroy(gameObject, 2);
        }
    }
}