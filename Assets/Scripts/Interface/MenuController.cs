using NGarden.Audio;
using NGarden.Main;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace NGarden.Interface
{
    public class MenuController : MonoBehaviour
    {
        [Header("Initial Presentation Animation")]
        [SerializeField] private MousePositionTracker mouseTracker;

        [Header("Presentation Objects")]
        [SerializeField] private RectTransform ninjaImageObject;
        [SerializeField] private RectTransform slimeImageGameObject;
        [SerializeField] private RectTransform ninjaGardenTextObject;
        [SerializeField] private RectTransform startButtonObject;
        [SerializeField] private RectTransform creditsButtonObject;
        [SerializeField] private RectTransform configButtonObject;
        [SerializeField] private RectTransform quitButtonObject;

        [Header("Presentation Timers")]
        [SerializeField] private float startAnimationDelayDuration;
        [SerializeField] private float ninjaGardenMoveDuration;
        [SerializeField] private float textToNinjaSlime;
        [SerializeField] private float ninjaSlimeMoveDuration;
        [SerializeField] private float ninjaSlimeToButtons;
        [SerializeField] private float buttonsMoveDuration;

        [Header("Canvas group")]
        [SerializeField] private CanvasGroup buttonsCanvasGroup;

        [Header("Scene Transition Animation")]
        [SerializeField] private SceneTransitionHandler sceneTransitionHelper;

        [Header("Canvas")]
        [SerializeField] private GameObject windowCanvas;

        [Header("Volumes")]
        [SerializeField] private Slider sfxVolumeSlider;
        [SerializeField] private Slider musicVolumeSlider;

        private void Awake()
        {
            var gameController = FindObjectOfType<GameController>();

            if (gameController)
            {
                Destroy(gameController.gameObject);
            }

            if (!PlayerPrefs.HasKey("sfx_volume"))
            {
                PlayerPrefs.SetFloat("sfx_volume", 1);
                PlayerPrefs.SetFloat("music_volume", 1);
            }

            sfxVolumeSlider.value = PlayerPrefs.GetFloat("sfx_volume");
            musicVolumeSlider.value = PlayerPrefs.GetFloat("music_volume");
        }

        private void Start()
        {
            StartCoroutine(IntroductionSequence());
            AudioManager.instance.PlayMusic("MenuMusic");
        }

        private IEnumerator IntroductionSequence()
        {
            buttonsCanvasGroup.interactable = false;

            ninjaGardenTextObject.anchoredPosition += Vector2.up * Screen.height;
            ninjaImageObject.anchoredPosition += Vector2.left * Screen.width;
            slimeImageGameObject.anchoredPosition += Vector2.right * Screen.width;
            startButtonObject.anchoredPosition += Vector2.down * Screen.height;
            creditsButtonObject.anchoredPosition += Vector2.down * Screen.height;
            configButtonObject.anchoredPosition += Vector2.left * Screen.width;
            quitButtonObject.anchoredPosition += Vector2.right * Screen.width;

            yield return new WaitForSeconds(startAnimationDelayDuration);

            ninjaGardenTextObject.LeanMoveY(0, ninjaGardenMoveDuration)
                .setEaseOutCubic();

            yield return new WaitForSeconds(textToNinjaSlime);

            ninjaImageObject.LeanMoveX(0, ninjaSlimeMoveDuration)
                .setEaseOutCubic();
            slimeImageGameObject.LeanMoveX(0, ninjaSlimeMoveDuration)
                .setEaseOutCubic();

            yield return new WaitForSeconds(ninjaSlimeToButtons);

            startButtonObject.LeanMoveY(0, buttonsMoveDuration)
                .setEaseOutCubic();
            creditsButtonObject.LeanMoveY(0, buttonsMoveDuration)
                .setEaseOutCubic();
            configButtonObject.LeanMoveX(0, buttonsMoveDuration)
                .setEaseOutCubic();
            quitButtonObject.LeanMoveX(0, buttonsMoveDuration)
                .setEaseOutCubic()
                .setOnComplete(() =>
                {
                    mouseTracker.MoveElements = true;
                    buttonsCanvasGroup.interactable = true;
                });
        }

        public void StartGameplay()
        {
            AudioManager.instance.PlaySFX("UIButtonClick");
            buttonsCanvasGroup.interactable = false;
            StartCoroutine(GameplaySceneLoadSequence());
        }

        public void ActivatePanel(UIElementEffector uIElement)
        {
            windowCanvas.SetActive(true);
            StartCoroutine(uIElement.ActivatePanel());
            AudioManager.instance.PlaySFX("UIButtonClick");
        }

        public void DeactivatePanel(UIElementEffector uIElement)
        {
            StartCoroutine(WaitPanelAnimation(uIElement));
            AudioManager.instance.PlaySFX("UIButtonClick");
        }

        private IEnumerator WaitPanelAnimation(UIElementEffector uIElement)
        {
            yield return StartCoroutine(uIElement.DeactivatePanel());
            windowCanvas.SetActive(false);
        }

        private IEnumerator GameplaySceneLoadSequence()
        {
            yield return StartCoroutine(sceneTransitionHelper.SceneTransitionAnimation());
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }

        public void QuitGame()
        {
            Application.Quit();
        }

        public void GetSFXNewVolume(float volume)
        {
            AudioManager.instance.SetSFXVolume(volume);
        }

        public void GetMusicNewVolume(float volume)
        {

            AudioManager.instance.SetMusicVolume(volume);
        }
    }
}
