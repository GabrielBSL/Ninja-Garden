using UnityEngine;

namespace NGarden.Scenario.Props
{
    public class Saw : MonoBehaviour
    {
        [SerializeField] private float speed;
        [SerializeField] private bool pingPong;

        [SerializeField] Vector2[] routeDirection;

        private Vector2[] routePositions;
        private int currentRouteIndex;

        private int returningCondition = 1;

        private bool running = false;
        private Vector2 initialPosition;

        private void Awake()
        {
            initialPosition = transform.position;
            running = true;

            routePositions = new Vector2[routeDirection.Length + 1];
            routePositions[0] = transform.position;

            for (int i = 1; i < routePositions.Length; i++)
            {
                routePositions[i] = routePositions[i - 1] + routeDirection[i - 1];
            }
        }

        // Update is called once per frame
        void Update()
        {
            if((Vector2)transform.position == routePositions[currentRouteIndex])
            {
                currentRouteIndex = (currentRouteIndex + returningCondition);

                if (pingPong && (currentRouteIndex < 0 || currentRouteIndex >= routePositions.Length))
                {
                    returningCondition *= -1;
                    currentRouteIndex = (currentRouteIndex + returningCondition);
                }
                else
                {
                    currentRouteIndex %= routePositions.Length;
                }
            }

            transform.position = Vector2.MoveTowards(transform.position, routePositions[currentRouteIndex], speed * Time.deltaTime);
        }

        private void OnDrawGizmos()
        {
            Vector2 currentSawPosition;

            if (!running)
            {
                currentSawPosition = transform.position;
            }
            else
            {
                currentSawPosition = initialPosition;
            }

            Vector2 positionAccumulative = Vector2.zero;

            for (int i = 0; i < routeDirection.Length; i++)
            {
                Gizmos.DrawLine(currentSawPosition + positionAccumulative, currentSawPosition + positionAccumulative + routeDirection[i]);
                positionAccumulative += routeDirection[i];
            }
        }
    }
}
