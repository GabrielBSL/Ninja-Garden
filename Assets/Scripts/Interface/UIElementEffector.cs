using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace NGarden.Interface
{
    public class UIElementEffector : MonoBehaviour
    {
        [Header("Animation")]
        [SerializeField] private LeanTweenType activationEaseType;
        [SerializeField] private float activationTime;
        [SerializeField] private LeanTweenType deactivationEaseType;
        [SerializeField] private float deactivationTime;

        [Header("Elements")]
        [SerializeField] private CanvasGroup elementCanvasGroup;
        [SerializeField] private Image background;
        [SerializeField] private RectTransform panel;
        [SerializeField] private int desiredBackgroundAlpha = 100;

        private Vector2 panelInitialPosition;

        public CanvasGroup ElementCanvasGroup { get
            {
                return elementCanvasGroup;
            }
            private set
            {
                elementCanvasGroup = value;
            }
        }

        private bool firstActivation = true;

        public IEnumerator ActivatePanel()
        {
            if (firstActivation)
            {
                firstActivation = false;

                panelInitialPosition = panel.anchoredPosition;
            }

            elementCanvasGroup.interactable = false;
            panel.anchoredPosition += Vector2.down * Screen.height * 2;
            panel.gameObject.SetActive(true);

            if (background)
            {
                LeanTween.value(0, desiredBackgroundAlpha, activationTime)
                    .setIgnoreTimeScale(true)
                    .setOnUpdate((float value) =>
                    {
                        background.color = new Color(0, 0, 0, value / 256);
                    });
            }

            panel.LeanMoveY(0, activationTime)
                    .setIgnoreTimeScale(true)
                    .setEase(activationEaseType);


            yield return new WaitForSecondsRealtime(activationTime);

            elementCanvasGroup.interactable = true;
        }

        public IEnumerator DeactivatePanel()
        {
            elementCanvasGroup.interactable = false;

            if (background)
            {
                LeanTween.value(desiredBackgroundAlpha, 0, deactivationTime)
                .setIgnoreTimeScale(true)
                .setOnUpdate((float value) =>
                {
                    background.color = new Color(0, 0, 0, value / 256);
                });
            }

            panel.LeanMoveY(panelInitialPosition.y + Vector2.down.y * Screen.height * 2, deactivationTime)
                .setIgnoreTimeScale(true)
                .setEase(deactivationEaseType);

            yield return new WaitForSecondsRealtime(deactivationTime);
            panel.gameObject.SetActive(false);
        }
    }
}