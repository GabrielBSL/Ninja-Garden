using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace NGarden.Interface
{
    public class SceneTransitionHandler : MonoBehaviour
    {
        [SerializeField] private RectTransform transitionCircle;
        [SerializeField] private float cirlceMovementDuration;

        // Start is called before the first frame update
        void Awake()
        {
            TryGetComponent(out CanvasScaler scaler);

            float screenCenterToVertice = Mathf.Sqrt(Mathf.Pow(scaler.referenceResolution.x, 2) + Mathf.Pow(scaler.referenceResolution.y, 2));
            transitionCircle.sizeDelta = new Vector2(screenCenterToVertice, screenCenterToVertice);

            transitionCircle.anchoredPosition = new Vector2(screenCenterToVertice, 0);
        }

        public IEnumerator SceneTransitionAnimation()
        {
            transitionCircle.LeanMoveX(0, cirlceMovementDuration)
                .setEaseOutCubic();

            yield return new WaitForSeconds(cirlceMovementDuration + .1f);
        }
    }
}
