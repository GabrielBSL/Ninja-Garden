using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NGarden.Utils;
using UnityEngine;

namespace NGarden.Scenario.Player
{
    public class PlayerMovement : MonoBehaviour
    {
        public PlayerController controller { get; set; }

        [Header("General")] 
        [SerializeField] private float actionTimeLimit;

        [Header("Movement")]
        [SerializeField] private float horizontalSpeed;
        
        [Header("Jump")]
        [SerializeField] private float jumpVelocity;
        [SerializeField] private float minHoldTime;
        [SerializeField] private float maxHoldTime;
        [SerializeField] private float gravityForce;
        [SerializeField] private float gravityForceOnFalling;
        [SerializeField] private int airJumps;

        [Header("Ground Detection")] 
        [SerializeField] private float distanceFromFoot;
        [SerializeField] private LayerMask groundLayer;

        [Header("CoyoteTime")]
        [SerializeField] private float noGroundJumpTime;
        [SerializeField] private float reachingGroundJumpTime;

        private struct Condition
        {
            public bool condition;
        }
        
        private Condition onGround = new Condition();
        private Condition onGoingOffGround = new Condition();
        private Condition jumpHolded = new Condition();

        private int airJumpCounter;

        private List<IEnumerator> actionList = new List<IEnumerator>();
        private Dictionary<IEnumerator, List<Condition>> actionConditions = new Dictionary<IEnumerator, List<Condition>>();
        
        private Coroutine jumpCoroutine;

        private void Update()
        {
            //Checa a lista de ações a cada update, vendo se tem alguma ação a ser realizada.
            foreach (var action in actionList.ToList())
            {
                var canRealiseAction = true;

                //Verifica se todas as condições para a realização da ação estão sendo atendidas.
                if (actionConditions[action].Any(condition => !condition.condition))
                {
                    canRealiseAction = false;
                    return;
                }
                
                //Realiza a ação e a retira da lista de ações;
                StartCoroutine(action);
                actionList.Remove(action);
            }
        }

        private void FixedUpdate()
        {
            CheckForGround();
            SetGravityByHorizontalVelocity();
        }

        private void SetGravityByHorizontalVelocity()
        {
            //Verifica a velocidade horizontal do personagem, alterando seu valor dependendo se ele está caindo ou não
            controller.Rigidbody2D.gravityScale = controller.Rigidbody2D.velocity.y > 0 ? gravityForce :
            gravityForceOnFalling;
        }

        private void CheckForGround()
        {
            //Cria-se duas variáveis que serão usadas na chamada de BoxCast para detecção do chão
                //Origin: ponto de origem do quadrado.
                //Size: tamanho do quadrado.
            var boxBounds = controller.BoxCollider2D.bounds;
            Vector2 origin = new Vector2(boxBounds.center.x, boxBounds.center.y - boxBounds.extents.y - (distanceFromFoot / 2) + .1f);
            Vector2 size = new Vector2(boxBounds.size.x, distanceFromFoot / 2);
            
            //Chama a função BoxCast da classe DrawingRaycast2D que, além de gerar a caixa, também a desenha no editor do Unity para fácil vizualização
            var playerOnGround = DrawingRaycast2D.BoxCast(origin, size, Vector2.down, .1f, groundLayer, Color.green, Color.red).collider;
            
            //Verifica se o jogador estava em contato o chão e deixou de estar, importante para o coyote time do pulo do abismo.
            if (onGround.condition && !playerOnGround)
            {
                StartCoroutine(SetOnGoingOffGroundByTime());
            }

            //Seta o onGround e, dependendo se o jogador está em contato com o chão ou não, muda o valor de pulos no ar.
            onGround.condition = playerOnGround;
            airJumpCounter = playerOnGround ? 0 : airJumpCounter;
        }
        
        //---------
        //InputReceivers
        //---------

        public void ReceiveHorizontalInput(float directionInput)
        {
            //Recebe o valor do direcional da esquerda e da direita, traduzindo-os em velocidade horizontal para o personagem
            controller.Rigidbody2D.velocity = new Vector2(directionInput * horizontalSpeed, controller.Rigidbody2D.velocity.y);
        }

        public void ReceiveVerticalInput(bool inputContext)
        {
            //Salva a informação de que o jogador está segurando o botão de pular ou não
            jumpHolded.condition = inputContext;

            if (!inputContext)
            {
                return;
            }

            //Cria as variáveis que serão usadas para determinar o tempo de vida da ação e suas condições
            float actionTime;
            List<Condition> conditions = new List<Condition>();

            //Verifica se o jogador está no chão ou se a condição de coyote time do abismo são verdadeiras 
            if (onGround.condition || onGoingOffGround.condition)
            {
                actionTime = actionTimeLimit;
            }
            else
            {
                //Verifica se o jogador ainda tem pulos no ar restantes
                if (airJumpCounter < airJumps)
                {
                    actionTime = actionTimeLimit;
                    airJumpCounter++;
                }
                else
                {
                    //Determina a condição de pular para quando o jogador encostar no chão e seu tempo de vida
                    actionTime = reachingGroundJumpTime;
                    conditions.Add(onGround);
                }
            }

            //Chama a função que salva as ações e condições por um certo período de tempo
            StartCoroutine(AddActionToList(actionTime, Jump(), conditions));
        }

        //---------
        //Timers
        //---------

        private IEnumerator AddActionToList(float duration, IEnumerator action, List<Condition> conditions)
        {
            //Adiciona a condição na lista de ação e as condições no dicionário de condições
            actionList.Add(action);
            actionConditions[action] = conditions;
            
            //Seta o tempo de vida da ação
            yield return new WaitForSeconds(duration);

            //Retira a ação da lista caso ela ainda esteja lá (ela não estará caso tenha sido acionada)
            if (actionList.Contains(action))
            {
                actionList.Remove(action);
            }
        }

        //Seta o booleano do coyote time do abismo pelo tempo pré-determinado pelo usuário
        private IEnumerator SetOnGoingOffGroundByTime()
        {
            onGoingOffGround.condition = true;
            yield return new WaitForSeconds(noGroundJumpTime);
            onGoingOffGround.condition = false;
        }
        
        //---------
        //Actions
        //---------

        private IEnumerator Jump()
        {
            //Reseta o booleano do coyote time do abismo
            onGoingOffGround.condition = false;
            float timePassed = 0;

            //Inicia o loop que modifica a velocidade vertical do jogador pelo valor pré-determinada pelo jogador
            while (timePassed < maxHoldTime)
            {
                //Caso o jogador não esteja pressionando o botão de pular, o loop é quebrado mais rápido, fazendo ele pular uma altura menor
                if (!jumpHolded.condition && timePassed > minHoldTime)
                {
                    break;
                }
                
                //Velocidade vertical é setada e o loop espera pelo próximo update físico
                controller.Rigidbody2D.velocity = new Vector2(controller.Rigidbody2D.velocity.x, jumpVelocity);
                yield return new WaitForFixedUpdate();

                timePassed += Time.fixedDeltaTime;
            }
        }
        
        //---------
        //Resets
        //---------

        public void ClearActions()
        {
            //Limpa todas as ações da lista
            actionList.Clear();
        }
    }
}
