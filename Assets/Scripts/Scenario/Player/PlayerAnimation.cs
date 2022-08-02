using System.Collections;
using UnityEngine;

namespace NGarden.Scenario.Player
{
    public class PlayerAnimation : MonoBehaviour
    {
        public PlayerController controller { get; set; }

        private bool isRight = true;

        private Coroutine currentAnimationCycle;
        private IEnumerator currentIenumerator;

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

                if (controller.Rigidbody2D.velocity.y != 0)
                {
                    if (controller.Rigidbody2D.velocity.y > 0)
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
    }
}
