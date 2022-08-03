using System.Collections;
using UnityEngine;

namespace NGarden.Scenario.Enemies
{
    public class EnemyAnimation : MonoBehaviour
    {
        public EnemyController controller { get; set; }

        [SerializeField] private Material blinkMaterial;
        [SerializeField] private float blinkTime;

        private SpriteRenderer spriteRenderer;
        private Material originalMaterial;

        private void Awake()
        {
            TryGetComponent(out spriteRenderer);
            originalMaterial = spriteRenderer.material;
        }

        public void PlayIndependentAnimation(string animName)
        {
            controller.Animator.Play(animName);
        }

        public void Blink()
        {
            StartCoroutine(BlinkState());
        }

        private IEnumerator BlinkState()
        {
            spriteRenderer.material = blinkMaterial;
            yield return new WaitForSeconds(blinkTime);
            spriteRenderer.material = originalMaterial;
        }
    }
}