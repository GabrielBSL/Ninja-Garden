using UnityEngine;

namespace NGarden.Scenario.Player
{
    [RequireComponent(typeof(PlayerAnimation))]
    [RequireComponent(typeof(PlayerMovement))]
    public class PlayerController : MonoBehaviour
    {
        private PlayerInputs playerInputs;

        private Rigidbody2D rigidbody2D;
        private BoxCollider2D boxCollider2D;
        private Animator animator;
        private PlayerMovement playerMovement;
        private PlayerAnimation playerAnimation;

        #region GetSetFunctions

        public BoxCollider2D BoxCollider2D
        {
            get => boxCollider2D;
            private set => boxCollider2D = value;
        }
        
        public Rigidbody2D Rigidbody2D
        {
            get => rigidbody2D;
            private set => rigidbody2D = value;
        }
        
        public Animator Animator
        {
            get => animator;
            private set => animator = value;
        }

        public PlayerMovement PlayerMovement
        {
            get => playerMovement;
            private set => playerMovement = value;
        }
        
        public PlayerAnimation PlayerAnimation
        {
            get => playerAnimation;
            private set => playerAnimation = value;
        }

        #endregion
        
        private void Awake()
        {
            //Salva os componentes do personagens, para futuro acesso por outras classes.
            TryGetComponent(out rigidbody2D);
            TryGetComponent(out boxCollider2D);
            TryGetComponent(out animator);
            
            TryGetComponent(out playerMovement);
            playerMovement.controller = this;
            TryGetComponent(out playerAnimation);
            playerAnimation.controller = this;

            //Cria a classe de PlayerInputs que registrará os inputs do jogador e informará em forma de chamadas de eventos.
            playerInputs = new PlayerInputs();

            playerInputs.Player.Horizontal.performed += ctx => NotifyHorizontalInput(ctx.ReadValue<Vector2>());
            playerInputs.Player.Horizontal.canceled += _ => NotifyHorizontalInput(Vector2.zero);

            playerInputs.Player.Jump.performed += _ => NotifyJumpInput(true);
            playerInputs.Player.Jump.canceled += _ => NotifyJumpInput(false);
            
            playerInputs.Player.Dash.performed += _ => NotifyDashInput(true);
        }

        private void OnEnable() => playerInputs.Enable();
        private void OnDisable() => playerInputs.Disable();


        private void NotifyHorizontalInput(Vector2 direction)
        {
            //Passa a informação da direção horizontal para o componente de movimentação
            playerMovement.ReceiveDirectionalInput(direction);
        }

        private void NotifyJumpInput(bool callbackContext)
        {
            //Passa a informação do pulo para o componente de movimentação
            playerMovement.ReceiveJumpInput(callbackContext);
        }
        
        private void NotifyDashInput(bool callbackContext)
        {
            //Passa a informação do dash para o componente de movimentação
            playerMovement.ReceiveDashInput();
        }

    }
}
