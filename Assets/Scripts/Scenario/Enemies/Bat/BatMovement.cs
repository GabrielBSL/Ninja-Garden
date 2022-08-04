using Pathfinding;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace NGarden.Scenario.Enemies
{
    public class BatMovement : EnemyMovement
    {
        [Header("Patrol Mode")]
        [SerializeField] private float patrolVelocity;
        [SerializeField] private float movingTime;
        [SerializeField] private float stopTime;
        [SerializeField] private float detectionRadius;
        [SerializeField] private bool rightFirst = true;
        [SerializeField] private LayerMask playerMask;

        private AIPath aiPath;
        private Seeker seeker;
        private AIDestinationSetter aiDestinationSetter;

        private Rigidbody2D rigidbody2D;

        private bool onPatrolMode = true;
        private bool facingRight;
        private int facingValue;

        private void Awake()
        {
            TryGetComponent(out aiPath);
            TryGetComponent(out seeker);
            TryGetComponent(out aiDestinationSetter);
            TryGetComponent(out rigidbody2D);

            seeker.enabled = false;
            aiPath.enabled = false;
            aiDestinationSetter.enabled = false;

            facingRight = rightFirst;
            facingValue = facingRight ? 1 : -1;

            StartCoroutine(PatrolMovement());

            if (!rightFirst)
            {
                transform.eulerAngles = new Vector3(0, 180, 0);
            }
        }

        private void FixedUpdate()
        {
            if (!onPatrolMode)
            {
                SeekManagement();
                return;
            }

            Collider2D hit = Physics2D.OverlapCircle(transform.position, detectionRadius, playerMask);

            Debug.DrawLine(transform.position - new Vector3(-detectionRadius, 0, 0), transform.position - new Vector3(detectionRadius, 0, 0));
            Debug.DrawLine(transform.position - new Vector3(0, -detectionRadius, 0), transform.position - new Vector3(0, detectionRadius, 0));

            if (hit)
            {
                StopAllCoroutines();
                aiDestinationSetter.target = hit.transform;
                aiPath.maxSpeed = speed;
                onPatrolMode = false;

                seeker.enabled = true;
                aiPath.enabled = true;
                aiDestinationSetter.enabled = true;
            }
        }

        private void SeekManagement()
        {
            aiPath.maxSpeed = Lock ? 0 : speed;

            if (Lock)
            {
                return;
            }

            controller.EnemyAnimation.PlayIndependentAnimation("Enemy_Walk");

            if (aiPath.desiredVelocity.x > .1f && !facingRight)
            {
                transform.eulerAngles = new Vector3(0, 0, 0);
                facingRight = true;
            }
            else if (aiPath.desiredVelocity.x < -.1f && facingRight)
            {
                transform.eulerAngles = new Vector3(0, 180, 0);
                facingRight = false;
            }
        }

        private IEnumerator PatrolMovement()
        {
            while (true)
            {
                rigidbody2D.velocity = new Vector2(patrolVelocity * facingValue, 0);
                yield return new WaitForSeconds(movingTime);

                rigidbody2D.velocity = new Vector2(0, 0);
                yield return new WaitForSeconds(movingTime);

                facingValue *= -1;
                facingRight = !facingRight;
                transform.eulerAngles = new Vector3(0, 90 - (90 * facingValue), 0);
            }
        }
    }
}