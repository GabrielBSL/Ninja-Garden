using System.Collections;
using UnityEngine;
using TMPro;
using NGarden.Main;
using UnityEngine.SceneManagement;
using NGarden.Audio;

namespace NGarden.Interface
{
    public class VictorySceneController : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI pointsText;
        [SerializeField] private SceneTransitionHandler sceneTransition;
        [SerializeField] private MousePositionTracker positionTracker;

        private int finalPoints;

        private void Awake()
        {
            positionTracker.MoveElements = true;

            var gameController = FindObjectOfType<GameController>();

            if (gameController)
            {
                finalPoints = gameController.CurrentPonts;
                Destroy(gameController.gameObject);
            }
            else
            {
                finalPoints = 0;
            }

            pointsText.text = "Your points: " + finalPoints.ToString();
        }

        private void Start()
        {
            AudioManager.instance.PlayMusic("MenuMusic");
        }

        public void ReturnToMenu()
        {
            AudioManager.instance.PlaySFX("UIButtonClick");
            StartCoroutine(WaitAnimationToReturnToMenu());
        }

        private IEnumerator WaitAnimationToReturnToMenu()
        {
            yield return StartCoroutine(sceneTransition.SceneTransitionAnimation());
            SceneManager.LoadScene(0);
        }
    }
}
