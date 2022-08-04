using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NGarden.Interface
{
    public class GameInterface : MonoBehaviour
    {
        [Header("HUD")]
        [SerializeField] private Slider healthSlider;
        [SerializeField] private Slider energySlider;
        [SerializeField] private TextMeshProUGUI pointsText;

        [Header("Canvas")]
        [SerializeField] private GameObject pauseCanvas;
        [SerializeField] private GameObject hudCanvas;
        [SerializeField] private SceneTransitionHandler transitionCanvas;

        [Header("Special Panels")]
        [SerializeField] private UIElementEffector gameoverPanel;
        [SerializeField] private UIElementEffector victoryPanel;

        [Header("Timers")]
        [SerializeField] private float gameoverPanelDelay;

        public event Action<bool> onPauseResume;
        public event Action<int> onLoadLevel;
        private List<UIElementEffector> effectorPanels = new List<UIElementEffector>();

        public void UpdatePointsText(int valueToDisplay)
        {
            pointsText.text = valueToDisplay.ToString();
        }

        public void UpdateHealthBar(float healthRatio)
        {
            healthSlider.value = healthRatio;
        }

        public void UpdateEnergyBar(float timeToRecharge)
        {
            LeanTween.value(0, 1, timeToRecharge)
                .setEaseLinear()
                .setOnUpdate((float value) =>
                {
                    energySlider.value = value;
                });
        }

        public void Pause(UIElementEffector panelEffector)
        {
            onPauseResume?.Invoke(true);

            if (!panelEffector)
            {
                return;
            }

            pauseCanvas.SetActive(true);
            panelEffector.gameObject.SetActive(true);
            StartCoroutine(panelEffector.ActivatePanel());
            effectorPanels.Add(panelEffector);
        }

        public void Resume(UIElementEffector panelEffector)
        {
            if (!panelEffector)
            {
                onPauseResume?.Invoke(false);
                return;
            }

            StartCoroutine(WaitPanelAnimationToResume(panelEffector));
        }

        public IEnumerator OpenGameoverPanel()
        {
            yield return new WaitForSeconds(gameoverPanelDelay);

            pauseCanvas.SetActive(true);
            ActivatePanel(gameoverPanel);
        }

        public void OpenLevelCompletePanel()
        {
            pauseCanvas.SetActive(true);
            ActivatePanel(victoryPanel);
        }

        public void ReloadLevel()
        {
            effectorPanels[effectorPanels.Count - 1].ElementCanvasGroup.interactable = false;
            StartCoroutine(TransitionSequence(0));
        }

        public void GoToNextLevel()
        {
            effectorPanels[effectorPanels.Count - 1].ElementCanvasGroup.interactable = false;
            StartCoroutine(TransitionSequence(1));
        }

        public void GoBackToMainMenu()
        {
            effectorPanels[effectorPanels.Count - 1].ElementCanvasGroup.interactable = false;
            StartCoroutine(TransitionSequence(2));
        }

        private IEnumerator TransitionSequence(int levelContext)
        {
            yield return StartCoroutine(transitionCanvas.SceneTransitionAnimation());
            onLoadLevel?.Invoke(levelContext);
        }

        private IEnumerator WaitPanelAnimationToResume(UIElementEffector panelEffector)
        {
            yield return StartCoroutine(panelEffector.DeactivatePanel());

            panelEffector.gameObject.SetActive(false);
            pauseCanvas.SetActive(false);
            onPauseResume?.Invoke(false);
        }

        public void ActivatePanel(UIElementEffector panelEffector)
        {
            panelEffector.gameObject.SetActive(true);
            StartCoroutine(panelEffector.ActivatePanel());

            if (effectorPanels.Count > 0)
            {
                effectorPanels[effectorPanels.Count - 1].ElementCanvasGroup.interactable = false;
            }
            effectorPanels.Add(panelEffector);
        }

        public void DeactivatePanel(UIElementEffector panelEffector)
        {
            StartCoroutine(WaitPanelAnimation(panelEffector));
            effectorPanels.Remove(panelEffector);
        }

        private IEnumerator WaitPanelAnimation(UIElementEffector panelEffector)
        {
            yield return StartCoroutine(panelEffector.DeactivatePanel());

            panelEffector.gameObject.SetActive(false);
            effectorPanels[effectorPanels.Count - 1].ElementCanvasGroup.interactable = true;
        }
    }
}