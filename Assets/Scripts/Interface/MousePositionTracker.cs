using UnityEngine;
using UnityEngine.InputSystem;

namespace NGarden.Interface
{
    public class MousePositionTracker : MonoBehaviour
    {
        [System.Serializable]
        private struct MovableObject
        {
            public GameObject objectToMove;
            public float distanceRatio;
            public bool isInverse;

            [HideInInspector]
            public RectTransform rect;
            [HideInInspector]
            public Vector2 initialPosition;
            [HideInInspector]
            public float inverseValue;
        }

        [SerializeField] private MovableObject[] gameObjctsToMove;

        public bool MoveElements { get; set; } = false;

        private void Awake()
        {
            for (int i = 0; i < gameObjctsToMove.Length; i++)
            {
                gameObjctsToMove[i].objectToMove.TryGetComponent(out RectTransform objectRectTransform);
                gameObjctsToMove[i].rect = objectRectTransform;
                gameObjctsToMove[i].initialPosition = objectRectTransform.anchoredPosition;
                gameObjctsToMove[i].inverseValue = gameObjctsToMove[i].isInverse ? -1 : 1;
            }
        }

        // Update is called once per frame
        void Update()
        {
            if (!MoveElements)
            {
                return;
            }

            Vector2 mousePosition = Mouse.current.position.ReadValue();

            float xFactor = mousePosition.x / Screen.width;
            float yFactor = mousePosition.y / Screen.height;

            for (int i = 0; i < gameObjctsToMove.Length; i++)
            {
                var obj = gameObjctsToMove[i];
                obj.rect.anchoredPosition = obj.initialPosition + (new Vector2(obj.distanceRatio * (xFactor - .5f), obj.distanceRatio * (yFactor - .5f)) * obj.inverseValue);
            }
        }
    }
}
