using System.Text;
using UnityEngine;
using UnityEngine.UI;
using RamboGame.Data;
using RamboGame.Systems;

namespace RamboGame.UI
{
    /// <summary>
    /// Retro 16-bit Main Menu for RAMBO: ANGKOR FOREST.
    /// Includes Start Game, Stage Select, Difficulty Toggle, High Scores, Controls guide, and Quit.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        private Font _font;
        private Text _diffLabel;
        private GameObject _highScoresPanel;
        private Text _highScoresBody;
        private GameObject _controlsPanel;

        private void Awake()
        {
            GameManager.EnsureInstance();
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            BuildMenuCanvas();
        }

        private void BuildMenuCanvas()
        {
            GameObject canvasGo = new GameObject("MainMenuCanvas");
            canvasGo.transform.SetParent(transform, false);
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(960, 540);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            EnsureEventSystem();

            // Golden Angkor Wat Pixel Art Backdrop
            GameObject bgGo = new GameObject("AngkorBackdrop");
            bgGo.transform.SetParent(canvasGo.transform, false);
            Image bgImg = bgGo.AddComponent<Image>();
            bgImg.sprite = KhmerArtGenerator.GetAngkorSkylineSprite();
            bgImg.preserveAspect = false;
            RectTransform bgRt = bgGo.GetComponent<RectTransform>();
            bgRt.anchorMin = Vector2.zero;
            bgRt.anchorMax = Vector2.one;
            bgRt.offsetMin = Vector2.zero;
            bgRt.offsetMax = Vector2.zero;

            // Dark translucent overlay for crisp arcade text readability
            CreatePanel(canvasGo.transform, "Overlay", Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, new Color(0.05f, 0.04f, 0.04f, 0.48f));

            // Title Header
            CreateText(canvasGo.transform, "RAMBO: ANGKOR FOREST", 40, new Color(1f, 0.84f, 0.24f), TextAnchor.MiddleCenter, new Vector2(0.5f, 1f), new Vector2(0f, -68f), new Vector2(760f, 56f));
            CreateText(canvasGo.transform, "16-BIT KHMER COMMANDO RUN & GUN", 16, new Color(0.98f, 0.90f, 0.72f), TextAnchor.MiddleCenter, new Vector2(0.5f, 1f), new Vector2(0f, -108f), new Vector2(560f, 26f));

            // Main Action Buttons
            SaveData save = SaveSystem.Load();
            CreateButton(canvasGo.transform, "START STAGE 1: ANGKOR FOREST", new Vector2(0f, -172f), new Vector2(340f, 40f), () => GameManager.EnsureInstance().StartNewGame(1));
            Button stage2Btn = CreateButton(canvasGo.transform, save.HighestUnlockedStage >= 2 ? "STAGE 2: TEMPLE OUTPOST" : "STAGE 2: TEMPLE OUTPOST (PLAY)", new Vector2(0f, -222f), new Vector2(340f, 38f), () => GameManager.EnsureInstance().StartNewGame(2));
            stage2Btn.interactable = true;

            _diffLabel = CreateText(canvasGo.transform, "", 15, new Color(1f, 0.90f, 0.45f), TextAnchor.MiddleCenter, new Vector2(0.5f, 1f), new Vector2(0f, -268f), new Vector2(340f, 24f));
            RefreshDifficultyLabel();
            CreateButton(canvasGo.transform, "CYCLE DIFFICULTY", new Vector2(0f, -304f), new Vector2(260f, 34f), CycleDifficulty);
            CreateButton(canvasGo.transform, "HIGH SCORES", new Vector2(-110f, -352f), new Vector2(200f, 34f), ToggleHighScores);
            CreateButton(canvasGo.transform, "CONTROLS", new Vector2(110f, -352f), new Vector2(200f, 34f), ToggleControls);
            CreateButton(canvasGo.transform, "QUIT", new Vector2(0f, -402f), new Vector2(180f, 32f), QuitGame);

            // High Scores Modal
            _highScoresPanel = CreatePanel(canvasGo.transform, "HighScoresPanel", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(460f, 330f), new Color(0.08f, 0.06f, 0.06f, 0.96f));
            CreateText(_highScoresPanel.transform, "TOP KHMER HEROES", 22, new Color(1f, 0.84f, 0.25f), TextAnchor.MiddleCenter, new Vector2(0.5f, 1f), new Vector2(0f, -30f), new Vector2(400f, 32f));
            _highScoresBody = CreateText(_highScoresPanel.transform, "", 14, Color.white, TextAnchor.UpperCenter, new Vector2(0.5f, 1f), new Vector2(0f, -72f), new Vector2(420f, 200f));
            CreateButton(_highScoresPanel.transform, "CLOSE", new Vector2(0f, -290f), new Vector2(160f, 32f), () => _highScoresPanel.SetActive(false));
            _highScoresPanel.SetActive(false);

            // Controls Modal
            _controlsPanel = CreatePanel(canvasGo.transform, "ControlsPanel", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(520f, 330f), new Color(0.08f, 0.06f, 0.06f, 0.96f));
            CreateText(_controlsPanel.transform, "CONTROLS (KEYBOARD & GAMEPAD)", 20, new Color(1f, 0.84f, 0.25f), TextAnchor.MiddleCenter, new Vector2(0.5f, 1f), new Vector2(0f, -30f), new Vector2(460f, 32f));
            CreateText(_controlsPanel.transform,
                "MOVE / 8-DIR AIM:  A/D or Arrow Keys + W/S\n" +
                "JUMP / DROP ONE-WAY:  SPACE or Z (S + SPACE to Drop)\n" +
                "SHOOT:  J, X, Left Ctrl, or Left Mouse\n" +
                "THROW GRENADE:  K, G, or Right Mouse\n" +
                "KAMPIT KNIFE MELEE:  L or E (Auto at point-blank)\n" +
                "AIM LOCK (STAND & AIM):  SHIFT\n" +
                "SWITCH WEAPON:  Q or TAB\n" +
                "PAUSE:  ESC or P",
                14, Color.white, TextAnchor.UpperLeft, new Vector2(0.5f, 1f), new Vector2(0f, -72f), new Vector2(460f, 200f));
            CreateButton(_controlsPanel.transform, "CLOSE", new Vector2(0f, -290f), new Vector2(160f, 32f), () => _controlsPanel.SetActive(false));
            _controlsPanel.SetActive(false);
        }

        private void CycleDifficulty()
        {
            GameManager gm = GameManager.EnsureInstance();
            int next = ((int)gm.ActiveDifficulty.Level + 1) % 3;
            gm.SetDifficulty((DifficultyLevel)next);
            RefreshDifficultyLabel();
        }

        private void RefreshDifficultyLabel()
        {
            GameManager gm = GameManager.EnsureInstance();
            _diffLabel.text = $"DIFFICULTY: {gm.ActiveDifficulty.DisplayName}";
        }

        private void ToggleHighScores()
        {
            _controlsPanel.SetActive(false);
            SaveData save = SaveSystem.Load();
            StringBuilder sb = new StringBuilder();
            if (save.HighScores.Count == 0)
            {
                sb.AppendLine("No scores recorded yet.");
                sb.AppendLine("Clear Angkor Forest to claim #1!");
            }
            else
            {
                for (int i = 0; i < save.HighScores.Count; i++)
                {
                    HighScoreEntry e = save.HighScores[i];
                    sb.AppendLine($"{i + 1}. {e.Score:D6}  [{e.Difficulty}]  {e.Date}");
                }
            }
            _highScoresBody.text = sb.ToString();
            _highScoresPanel.SetActive(!_highScoresPanel.activeSelf);
        }

        private void ToggleControls()
        {
            _highScoresPanel.SetActive(false);
            _controlsPanel.SetActive(!_controlsPanel.activeSelf);
        }

        private void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void EnsureEventSystem()
        {
            if (FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() != null) return;
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<UnityEngine.EventSystems.EventSystem>();
#if ENABLE_INPUT_SYSTEM
            es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
#endif
        }

        private GameObject CreatePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 pos, Vector2 size, Color color)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Image img = go.AddComponent<Image>();
            img.color = color;
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return go;
        }

        private Text CreateText(Transform parent, string content, int fontSize, Color color, TextAnchor align, Vector2 anchor, Vector2 pos, Vector2 size)
        {
            GameObject go = new GameObject("Text");
            go.transform.SetParent(parent, false);
            Text txt = go.AddComponent<Text>();
            txt.font = _font;
            txt.text = content;
            txt.fontSize = fontSize;
            txt.fontStyle = FontStyle.Bold;
            txt.color = color;
            txt.alignment = align;
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return txt;
        }

        private Button CreateButton(Transform parent, string label, Vector2 pos, Vector2 size, UnityEngine.Events.UnityAction onClick)
        {
            GameObject go = CreatePanel(parent, $"Btn_{label}", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), pos, size, new Color(0.58f, 0.14f, 0.12f, 1f));
            Button btn = go.AddComponent<Button>();
            btn.onClick.AddListener(() =>
            {
                GameEvents.RaisePlaySfx(SfxType.UiClick);
                onClick?.Invoke();
            });
            Text t = CreateText(go.transform, label, 15, new Color(1f, 0.94f, 0.74f), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), Vector2.zero, size);
            t.raycastTarget = false;
            return btn;
        }
    }
}
