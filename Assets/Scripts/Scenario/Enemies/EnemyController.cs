using NGarden.Audio;
using NGarden.Main;
using System;
using UnityEngine;

namespace NGarden.Scenario.Enemies
{
    public class EnemyController : MonoBehaviour
    {
        [SerializeField] private int defeatPoints;

        private event Action<int> onEnemyDefeated;

        private Rigidbody2D rigidbody2D;
        private Animator animator;
        private BoxCollider2D boxCollider2D;
        private CircleCollider2D circleCollider2D;
        private EnemyAnimation enemyAnimation;
        private EnemyHealth enemyHealth;
        private EnemyAttack enemyAttack;
        private EnemyMovement enemyMovement;

        #region GetSetFunctions

        public BoxCollider2D BoxCollider2D
        {
            get => boxCollider2D;
            private set => boxCollider2D = value;
        }
        public CircleCollider2D CircleCollider2D
        {
            get => circleCollider2D;
            private set => circleCollider2D = value;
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

        public EnemyMovement EnemyMovement
        {
            get => enemyMovement;
            private set => enemyMovement = value;
        }

        public EnemyAnimation EnemyAnimation
        {
            get => enemyAnimation;
            private set => enemyAnimation = value;
        }

        public EnemyAttack EnemyAttack
        {
            get => enemyAttack;
            private set => enemyAttack = value;
        }

        public EnemyHealth EnemyHealth
        {
            get => enemyHealth;
            private set => enemyHealth = value;
        }

        #endregion

        private void Awake()
        {
            TryGetComponent(out rigidbody2D);
            TryGetComponent(out boxCollider2D);
            TryGetComponent(out circleCollider2D);
            TryGetComponent(out animator);
            TryGetComponent(out enemyMovement);
            TryGetComponent(out enemyAttack);
            TryGetComponent(out enemyHealth);
            TryGetComponent(out enemyAnimation);

            enemyHealth.controller = this;
            enemyMovement.controller = this;
            enemyAnimation.controller = this;
        }

        private void OnEnable()
        {
            onEnemyDefeated += GameController.Instance.EnemyDefeated;
        }
        private void OnDisable()
        {
            onEnemyDefeated -= GameController.Instance.EnemyDefeated;
        }

        public void NotifyDamageReceived(bool isDead)
        {
            AudioManager.instance.PlaySFX("EnemyHit");
            enemyAnimation.Blink();
            LockEnemy();

            if (isDead)
            {
                if (boxCollider2D)
                {
                    boxCollider2D.enabled = false;
                }
                if (circleCollider2D)
                {
                    circleCollider2D.enabled = false;
                }
                if (rigidbody2D)
                {
                    rigidbody2D.isKinematic = true;
                }
                enemyAnimation.PlayIndependentAnimation("Enemy_Death");
            }
            else
            {
                enemyAnimation.PlayIndependentAnimation("Enemy_Hurt");
            }
        }

        public void LockEnemy()
        {
            enemyMovement.StopAllCoroutines();
            enemyMovement.Lock = true;
            rigidbody2D.velocity = Vector2.zero;
            enemyHealth.Lock = true;
        }

        //AnimationCall
        public void UnlockEnemy()
        {
            enemyMovement.Lock = false;
            enemyHealth.Lock = false;
        }

        //AnimationCall
        public void DestroyEnemy()
        {
            onEnemyDefeated?.Invoke(defeatPoints);
            Destroy(gameObject);
        }
    }
}
