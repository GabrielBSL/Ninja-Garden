using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace NGarden.Scenario.Player
{
    public class PlayerAnimation : MonoBehaviour
    {
        public PlayerController controller { get; set; }

        [Header("Death")]
        [SerializeField] private GameObject deathParticleEffect;

        [Header("blink")]
        [SerializeField] private float blinkFrequence;

        [Header("Dash")]
        [SerializeField] private GameObject ghostReference;
        [SerializeField] private float spawnFrequence;
        [SerializeField] private float ghostDuration;
        [SerializeField] private int ghostsInitialAmount;

        private SpriteRenderer spriteRenderer;

        private bool isRight = true;

        private Coroutine currentAnimationCycle;
        private IEnumerator currentIenumerator;

        private Queue<GameObject> dashGhosts = new Queue<GameObject>();
        private Dictionary<GameObject, SpriteRenderer> ghostsSpriteRenderer = new Dictionary<GameObject, SpriteRenderer>();

        private void Awake()
        {
            TryGetComponent(out spriteRenderer);

            for (int i = 0; i < ghostsInitialAmount; i++)
            {
                GameObject newGhost = Instantiate(ghostReference);
                newGhost.TryGetComponent(out SpriteRenderer ghostSpriteRenderer);

                ghostsSpriteRenderer[newGhost] = ghostSpriteRenderer;
                dashGhosts.Enqueue(newGhost);
                newGhost.SetActive(false);
            }
        }

        private void Start()
        {
            currentAnimationCycle = StartCoroutine(CommonAnimationCycle());
        }

        private void FixedUpdate()
        {
            RotateObject();
        }
        
        //Verifica a direção por onde o jogador está se movento e gira o personagem para tal direção
        private void RotateObject()
        {
            if (controller.Rigidbody2D.velocity.x > .1f && !isRight)
            {
                isRight = true;
                transform.eulerAngles = Vector3.zero;
            }
            else if(controller.Rigidbody2D.velocity.x < -.1f && isRight)
            {
                isRight = false;
                transform.eulerAngles = new Vector3(0,180, 0);
            }
        }

        public void SetCommonAnimationCycle()
        {
            if(currentIenumerator == CommonAnimationCycle())
            {
                return;
            }

            StopCoroutine(currentAnimationCycle);
            currentAnimationCycle = StartCoroutine(CommonAnimationCycle());
            currentIenumerator = CommonAnimationCycle();
        }

        public void SetWallClimbingAnimationCycle()
        {
            if (currentIenumerator == WallClimbingAnimationCycle())
            {
                return;
            }

            StopCoroutine(currentAnimationCycle);
            currentAnimationCycle = StartCoroutine(WallClimbingAnimationCycle());
            currentIenumerator = WallClimbingAnimationCycle();
        }


        //---------------
        //AnimationCycles
        //---------------

        //Verifica a velocidade horizontal e vertical para determinar animações como idle, run, jump e fall
        private IEnumerator CommonAnimationCycle()
        {
            while (true)
            {
                yield return null;

                if (Mathf.Abs(controller.Rigidbody2D.velocity.y) > .1f)
                {
                    if (controller.Rigidbody2D.velocity.y > .1f)
                    {
                        controller.Animator.Play("Ninja_Jump");
                        continue;
                    }

                    controller.Animator.Play("Ninja_Fall");
                    continue;
                }

                if (Mathf.Abs(controller.Rigidbody2D.velocity.x) > .1f)
                {
                    controller.Animator.Play("Ninja_Run");
                    continue;
                }

                controller.Animator.Play("Ninja_Idle");
            }
        }

        //Verifica a velocidade vertical para determinar a velocidade da animação
        private IEnumerator WallClimbingAnimationCycle()
        {
            while (true)
            {
                yield return null;

                controller.Animator.Play("Ninja_Climb");

                if (Mathf.Abs(controller.Rigidbody2D.velocity.y) > .1f)
                {
                    controller.Animator.SetFloat("AnimVelocity", controller.Rigidbody2D.velocity.y > .1f ? 1 : -1);
                    continue;
                }

                controller.Animator.SetFloat("AnimVelocity", 0);
            }
        }

        public void PlayIndependAnimation(string animationName)
        {
            StopCoroutine(currentAnimationCycle);
            controller.Animator.Play(animationName);
        }

        public void StartBlinkSprite(float duration)
        {
            StartCoroutine(BlinkState(duration));
        }

        private IEnumerator BlinkState(float duration)
        {
            float timePassed = 0;
            bool toEnable = false;

            while (timePassed < duration)
            {
                spriteRenderer.enabled = toEnable;

                yield return new WaitForSeconds(blinkFrequence);
                toEnable = !toEnable;
                timePassed += blinkFrequence;
            }

            spriteRenderer.enabled = true;
        }

        public void StartDashEffect(float duration)
        {
            StartCoroutine(dashEffector(duration));
        }

        private IEnumerator dashEffector(float duration)
        {
            float timePassed = 0;

            while(timePassed < duration)
            {
                if(dashGhosts.Count == 0)
                {
                    GameObject newGhost = Instantiate(ghostReference);
                    newGhost.TryGetComponent(out SpriteRenderer ghostSpriteRenderer);

                    ghostsSpriteRenderer[newGhost] = ghostSpriteRenderer;
                    dashGhosts.Enqueue(newGhost);
                    newGhost.SetActive(false);
                }

                GameObject ghostToSpawn = dashGhosts.Dequeue();
                ghostToSpawn.transform.position = transform.position;
                ghostToSpawn.SetActive(true);

                LeanTween.value(1, 0, ghostDuration)
                    .setOnUpdate((float value) =>
                    {
                        ghostsSpriteRenderer[ghostToSpawn].color = new Color(value, Mathf.Max(value / 2, 0), Mathf.Max(value / 3, 0), value);
                        ghostsSpriteRenderer[ghostToSpawn].sprite = spriteRenderer.sprite;
                    })
                    .setOnComplete(() =>
                    {
                        dashGhosts.Enqueue(ghostToSpawn);
                        ghostToSpawn.SetActive(false);
                    });

                yield return new WaitForSeconds(spawnFrequence);
                timePassed += spawnFrequence;
            }
        }

        public void InstantiateDeathParticleEffect()
        {
            Instantiate(deathParticleEffect, transform.position, Quaternion.identity);
        }
    }
}
