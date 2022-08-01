using System;
using UnityEngine;
using UnityEngine.PlayerLoop;

namespace NGarden.Scenario.Player
{
    public class PlayerAnimation : MonoBehaviour
    {
        public PlayerController controller { get; set; }

        private bool isRight;
        private bool automaticAnimation = true;
        
        private void FixedUpdate()
        {
            RotateObject();
            SetCommonAnimations();
        }
        
        //Verifica a direção por onde o jogador está se movento e gira o personagem para tal direção
        private void RotateObject()
        {
            if (controller.Rigidbody2D.velocity.x > 0 && !isRight)
            {
                isRight = true;
                transform.eulerAngles = Vector3.zero;
            }
            else if(controller.Rigidbody2D.velocity.x < 0 && isRight)
            {
                isRight = false;
                transform.eulerAngles = new Vector3(0,180, 0);
            }
        }

        //Verifica a velocidade horizontal e vertical para determinar animações como idle, run, jump e fall
        private void SetCommonAnimations()
        {
            if (!automaticAnimation)
            {
                return;
            }

            if (controller.Rigidbody2D.velocity.y != 0)
            {
                if (controller.Rigidbody2D.velocity.y > 0)
                {
                    controller.Animator.Play("Ninja_Jump");
                    return;
                }
                
                controller.Animator.Play("Ninja_Fall");
                return;
            }
            
            if (controller.Rigidbody2D.velocity.x != 0)
            {
                controller.Animator.Play("Ninja_Run");
                return;
            }
            
            controller.Animator.Play("Ninja_Idle");
        }
    }
}
