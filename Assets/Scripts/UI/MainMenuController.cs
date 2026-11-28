using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Cubotris.Gameplay;

namespace Cubotris.UI
{
    /// <summary>Controls navigation between the main menu, options and the game.</summary>
    [DisallowMultipleComponent]
    public sealed class MainMenuController : MonoBehaviour
    {
        [SerializeField] private CanvasGroup notificationPanel;
        [SerializeField] private Text notificationText;
        [SerializeField] private Button firstButton;
        [SerializeField] private GameObject optionsPanel;
        [SerializeField] private GameObject[] mainMenuContent;
        [SerializeField] private Selectable firstOption;
        [SerializeField] private Button optionsButton;
        [SerializeField] private Text bestScoreText;
        [SerializeField] private Text bestPlayerText;
        [SerializeField] private GameObject recordsPanel;
        [SerializeField] private Button recordsButton;
        [SerializeField, Min(0.1f)] private float messageDuration = 3.5f;
        [SerializeField, Min(0.01f)] private float fadeDuration = 0.15f;

        private Coroutine notificationRoutine;
        public Text modeText;
        public Text lineRuleText;
        public Button continueButton;

        /// <summary>Alterna entre Modo Vuelta y Clásico; se guarda para la próxima partida.</summary>
        public void ToggleLineRule()
        {
            GameSelection.LineRule = GameSelection.LineRule == LineRuleKind.Vuelta ? LineRuleKind.Clasico : LineRuleKind.Vuelta;
            RefreshBest();
        }

        private void OnEnable()
        {
            HideNotification();
            RefreshBest();
            RefreshNavigation();
        }

        private void Start()
        {
            if (EventSystem.current != null && firstButton != null)
                EventSystem.current.SetSelectedGameObject(firstButton.gameObject);
        }

        private void RefreshNavigation()
        {
            if(continueButton==null)return;
            continueButton.interactable=GameSave.Store.HasSave;
            var items=new System.Collections.Generic.List<Selectable>();
            foreach(string name in new[]{"PlayButton","ContinueButton","LineRuleButton","ModeButton","RecordsButton","StatisticsButton","OptionsButton","ExitButton"})
            {var t=firstButton.transform.parent.Find(name);if(t!=null){var b=t.GetComponent<Button>();if(b.interactable)items.Add(b);}}
            for(int i=0;i<items.Count;i++)items[i].navigation=new Navigation{mode=Navigation.Mode.Explicit,selectOnUp=items[(i+items.Count-1)%items.Count],selectOnDown=items[(i+1)%items.Count],selectOnLeft=items[(i+items.Count-1)%items.Count],selectOnRight=items[(i+1)%items.Count]};
        }

        public void Play()
        {
            if (recordsPanel.activeSelf || optionsPanel.activeSelf || SettingsOverlay.OpenCount>0) return;
            GameSelection.PracticeFace=-1;
            SceneManager.LoadScene("Game");
        }

        public void RefreshBest()
        {
            if (modeText != null) modeText.text = "MODO: "+DifficultyRules.Label(GameSelection.Mode);
            if (lineRuleText != null) lineRuleText.text = "MODO: "+GameSelection.LineRuleLabel(GameSelection.LineRule);
            if (bestScoreText != null) bestScoreText.text = BestScoreStore.Best.ToString();
            if (bestPlayerText != null) bestPlayerText.text = BestScoreStore.PlayerName;
        }
        public void OpenRecords()
        {
            if (recordsPanel.activeSelf || optionsPanel.activeSelf) return;
            HideNotification();
            foreach (var section in mainMenuContent) section.SetActive(false);
            recordsPanel.SetActive(true);
        }
        public void CloseRecords()
        {
            recordsPanel.SetActive(false);
            foreach (var section in mainMenuContent) section.SetActive(true);
            RefreshBest();
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(recordsButton.gameObject);
        }

        public void OpenOptions()
        {
            if (optionsPanel == null || optionsPanel.activeSelf || recordsPanel.activeSelf)
                return;

            StopAllCoroutines();
            notificationRoutine = null;
            HideNotification();
            foreach (var section in mainMenuContent)
                section.SetActive(false);

            optionsPanel.SetActive(true);
            if (EventSystem.current != null && firstOption != null)
                EventSystem.current.SetSelectedGameObject(firstOption.gameObject);
        }

        public void CloseOptions()
        {
            if (optionsPanel == null || !optionsPanel.activeSelf)
                return;

            optionsPanel.SetActive(false);
            foreach (var section in mainMenuContent)
                section.SetActive(true);

            if (EventSystem.current != null && optionsButton != null)
                EventSystem.current.SetSelectedGameObject(optionsButton.gameObject);
        }

        public void Exit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void ShowNotification(string message)
        {
            if (notificationPanel == null || notificationText == null)
                return;

            if (notificationRoutine != null)
                StopCoroutine(notificationRoutine);

            notificationText.text = message;
            notificationPanel.gameObject.SetActive(true);
            notificationRoutine = StartCoroutine(DisplayNotification());
        }

        private IEnumerator DisplayNotification()
        {
            yield return FadeTo(1f);
            yield return new WaitForSecondsRealtime(messageDuration);
            yield return FadeTo(0f);
            notificationPanel.gameObject.SetActive(false);
            notificationRoutine = null;
        }

        private IEnumerator FadeTo(float target)
        {
            float initial = notificationPanel.alpha;
            float elapsed = 0f;
            float duration = Mathf.Max(0.01f, fadeDuration);
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                notificationPanel.alpha = Mathf.Lerp(initial, target, elapsed / duration);
                yield return null;
            }
            notificationPanel.alpha = target;
        }

        private void OnDisable()
        {
            StopAllCoroutines();
            notificationRoutine = null;
            HideNotification();
        }

        private void HideNotification()
        {
            if (notificationPanel == null)
                return;

            notificationPanel.alpha = 0f;
            notificationPanel.interactable = false;
            notificationPanel.blocksRaycasts = false;
            notificationPanel.gameObject.SetActive(false);
        }
    }
}
