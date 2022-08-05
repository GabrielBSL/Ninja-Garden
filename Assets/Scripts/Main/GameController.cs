using NGarden.Audio;
using NGarden.Interface;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace NGarden.Main
{
    public class GameController : MonoBehaviour
    {
        public static GameController Instance;

        private event Action<int> onPointsUpdate;
        private event Action<float> onHealthUpdate;
        private event Action<float> onDashUpdate;

        public event Action<bool> onPauseResume;

        public int CurrentPonts { get; private set; }
        private GameInterface gameInterface;

        private void Awake()
        {
            if(Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            SceneManager.sceneLoaded += SetVariablesOnNewScene;
        }

        private void EnableActionSubscriptionsAndMusic()
        {
            gameInterface = FindObjectOfType<GameInterface>();

            if(gameInterface == null)
            {
                return;
            }

            onPointsUpdate += gameInterface.UpdatePointsText;
            onHealthUpdate += gameInterface.UpdateHealthBar;
            onDashUpdate += gameInterface.UpdateEnergyBar;

            gameInterface.onPauseResume += PauseResume;
            gameInterface.onLoadLevel += LoadSceneByIndex;

            AudioManager.instance.PlayMusic("GameplayMusic");
        }

        private void DisableActionSubscriptions()
        {
            onPointsUpdate -= gameInterface.UpdatePointsText;
            onHealthUpdate -= gameInterface.UpdateHealthBar;
            onDashUpdate -= gameInterface.UpdateEnergyBar;

            gameInterface.onPauseResume -= PauseResume;
            gameInterface.onLoadLevel -= LoadSceneByIndex;
        }

        public void PlayerHitted(float healthRatio)
        {
            onHealthUpdate?.Invoke(healthRatio);

            if (healthRatio == 0)
            {
                StartCoroutine(gameInterface.OpenGameoverPanel());
            }
        }

        public void ReceiveDashConfirmation(float timeToRecharge)
        {
            onDashUpdate?.Invoke(timeToRecharge);
        }

        public void EnemyDefeated(int points)
        {
            UpdatePoints(points);
        }

        public void UpdatePoints(int points)
        {
            CurrentPonts += points;
            onPointsUpdate?.Invoke(CurrentPonts);
        }

        public void PauseResume(bool toPause)
        {
            onPauseResume?.Invoke(toPause);

            Time.timeScale = toPause ? 0 : 1;
        }

        public void StartEndStageSequence()
        {
            Time.timeScale = 0;
            gameInterface.OpenLevelCompletePanel();
        }

        //Contexto:
            //0 = recarregar cena
            //1 - carregar próxima cena
            //2 - carregar menu
        private void LoadSceneByIndex(int sceneContext)
        {
            DisableActionSubscriptions();
            Time.timeScale = 1;

            if(sceneContext == 0)
            {
                CurrentPonts = 0;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
            if (sceneContext == 1)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
            }
            if (sceneContext == 2)
            {
                SceneManager.LoadScene(0);
            }
        }

        private void SetVariablesOnNewScene(Scene scene, LoadSceneMode loadSceneMode)
        {
            EnableActionSubscriptionsAndMusic();
            onPointsUpdate?.Invoke(CurrentPonts);
        }
    }
}