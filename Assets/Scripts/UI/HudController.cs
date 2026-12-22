using UnityEngine;
using UnityEngine.UI;
using RamboGame.Audio;
using RamboGame.Data;
using RamboGame.Systems;

namespace RamboGame.UI
{
    /// <summary>
    /// Retro 16-bit Angkor-gold & Khmer-crimson event-driven HUD, Boss Bar, Pause Menu,
    /// Stage Clear Summary, and Game Over / Victory screens.
    /// Automatically builds its Canvas UI cleanly if not manually wired in the Inspector.
    /// </summary>
    public class HudController : MonoBehaviour
    {
        private Text _hpText;
        private Image _hpFill;
        private Text _livesText;
        private Text _weaponText;
        private Text _grenadeText;
        private Text _scoreText;
        private Text _powText;
        private Text _shieldBadge;
        private Text _bannerText;
        private float _bannerTimer;

        private GameObject _bossPanel;
        private Text _bossNameText;
        private Image _bossFill;

        private GameObject _pausePanel;
        private Slider _masterSlider;
        private Slider _musicSlider;
        private Slider _sfxSlider;

        private GameObject _endPanel;
        private Text _endTitle;
        private Text _endBody;
        private Button _nextStageBtn;
        private Button _retryBtn;

        private Font _font;

        private void Awake()
        {
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            BuildRetroHudCanvas();
        }

        private void OnEnable()
        {
            GameEvents.OnPlayerHealthChanged += HandleHealthChanged;
            GameEvents.OnPlayerLivesChanged += HandleLivesChanged;
            GameEvents.OnPlayerShieldChanged += HandleShieldChanged;
            GameEvents.OnWeaponChanged += HandleWeaponChanged;
            GameEvents.OnGrenadesChanged += HandleGrenadesChanged;
            GameEvents.OnScoreChanged += HandleScoreChanged;
            GameEvents.OnPowsRescuedChanged += HandlePowsChanged;
            GameEvents.OnBossSpawned += HandleBossSpawned;
            GameEvents.OnBossHealthChanged += HandleBossHealth;
            GameEvents.OnBossDefeated += HandleBossDefeated;
            GameEvents.OnPauseToggled += HandlePauseToggled;
            GameEvents.OnStageCleared += HandleStageCleared;
            GameEvents.OnGameOver += HandleGameOver;
            GameEvents.OnStatusBanner += ShowBanner;
        }

        private void OnDisable()
        {
            GameEvents.OnPlayerHealthChanged -= HandleHealthChanged;
            GameEvents.OnPlayerLivesChanged -= HandleLivesChanged;
            GameEvents.OnPlayerShieldChanged -= HandleShieldChanged;
            GameEvents.OnWeaponChanged -= HandleWeaponChanged;
            GameEvents.OnGrenadesChanged -= HandleGrenadesChanged;
            GameEvents.OnScoreChanged -= HandleScoreChanged;
            GameEvents.OnPowsRescuedChanged -= HandlePowsChanged;
            GameEvents.OnBossSpawned -= HandleBossSpawned;
            GameEvents.OnBossHealthChanged -= HandleBossHealth;
            GameEvents.OnBossDefeated -= HandleBossDefeated;
            GameEvents.OnPauseToggled -= HandlePauseToggled;
            GameEvents.OnStageCleared -= HandleStageCleared;
            GameEvents.OnGameOver -= HandleGameOver;
            GameEvents.OnStatusBanner -= ShowBanner;
        }

        private void Update()
        {
            if (_bannerTimer > 0f)
            {
                _bannerTimer -= Time.unscaledDeltaTime;
                if (_bannerTimer <= 0f && _bannerText != null)
                {
                    _bannerText.gameObject.SetActive(false);
                }
            }
        }

        private void HandleHealthChanged(int cur, int max)
        {
            if (_hpText != null) _hpText.text = $"HP {cur}/{max}";
            if (_hpFill != null) _hpFill.fillAmount = max > 0 ? Mathf.Clamp01((float)cur / max) : 0f;
        }

        private void HandleLivesChanged(int lives)
        {
            if (_livesText != null) _livesText.text = $"LIVES x{lives}";
        }

        private void HandleShieldChanged(bool active)
        {
            if (_shieldBadge != null) _shieldBadge.gameObject.SetActive(active);
        }

        private void HandleWeaponChanged(string name, int ammo, bool infinite)
        {
            if (_weaponText != null)
            {
                string ammoStr = infinite ? "INF" : ammo.ToString();
                _weaponText.text = $"WPN: {name} [{ammoStr}]";
            }
        }

        private void HandleGrenadesChanged(int count)
        {
            if (_grenadeText != null) _grenadeText.text = $"GRENADE x{count}";
        }

        private void HandleScoreChanged(int score, int hi)
        {
            if (_scoreText != null) _scoreText.text = $"1P {score:D6}   HI {hi:D6}";
        }

        private void HandlePowsChanged(int rescued, int total)
        {
            if (_powText != null) _powText.text = $"POW {rescued}/{total}";
        }

        private void HandleBossSpawned(string bossName, int cur, int max)
        {
            if (_bossPanel != null) _bossPanel.SetActive(true);
            if (_bossNameText != null) _bossNameText.text = bossName;
            HandleBossHealth(cur, max);
        }

        private void HandleBossHealth(int cur, int max)
        {
            if (_bossFill != null) _bossFill.fillAmount = max > 0 ? Mathf.Clamp01((float)cur / max) : 0f;
        }

        private void HandleBossDefeated()
        {
            if (_bossPanel != null) _bossPanel.SetActive(false);
        }

        private void HandlePauseToggled(bool paused)
        {
            if (_pausePanel != null) _pausePanel.SetActive(paused);
            if (paused && AudioManager.Instance != null)
            {
                _masterSlider.SetValueWithoutNotify(AudioManager.Instance.MasterVolume);
                _musicSlider.SetValueWithoutNotify(AudioManager.Instance.MusicVolume);
                _sfxSlider.SetValueWithoutNotify(AudioManager.Instance.SfxVolume);
            }
        }

        private void HandleStageCleared(int score, int enemies, int pows, float clearTime)
        {
            if (_endPanel == null) return;
            _endPanel.SetActive(true);
            _endTitle.text = "STAGE CLEAR! — ANGKOR SECURED";
            _endTitle.color = new Color(1f, 0.84f, 0.25f);
            _endBody.text = $"SCORE: {score}\nENEMIES DEFEATED: {enemies}\nPOWs RESCUED: {pows}\nCLEAR TIME: {clearTime:F1}s";
            _nextStageBtn.gameObject.SetActive(true);
            _retryBtn.gameObject.SetActive(false);
        }

        private void HandleGameOver(int finalScore, bool victory)
        {
            if (_endPanel == null) return;
            _endPanel.SetActive(true);
            _endTitle.text = victory ? "VICTORY! — KHMER HERO OF ANGKOR" : "GAME OVER";
            _endTitle.color = victory ? new Color(1f, 0.86f, 0.28f) : new Color(0.95f, 0.25f, 0.22f);
            _endBody.text = victory
                ? $"ALL STAGES CLEARED!\nFINAL SCORE: {finalScore}\nTHE ANGKOR FOREST IS FREE."
                : $"MISSION FAILED\nFINAL SCORE: {finalScore}\nPRESS RETRY TO FIGHT AGAIN.";
            _nextStageBtn.gameObject.SetActive(false);
            _retryBtn.gameObject.SetActive(true);
        }

        private void ShowBanner(string msg)
        {
            if (_bannerText == null) return;
            _bannerText.text = msg;
            _bannerText.gameObject.SetActive(true);
            _bannerTimer = 2.6f;
        }

        private void BuildRetroHudCanvas()
        {
            GameObject canvasGo = new GameObject("RamboHUDCanvas");
            canvasGo.transform.SetParent(transform, false);
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(960, 540);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            EnsureEventSystem();

            // Top retro arcade HUD bar
            GameObject topBar = CreatePanel(canvasGo.transform, "TopBar", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, 0f), new Vector2(0f, 64f), new Color(0.08f, 0.06f, 0.06f, 0.82f));

            // HP bar + label
            GameObject hpBg = CreatePanel(topBar.transform, "HpBg", new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(18f, 8f), new Vector2(170f, 16f), new Color(0.28f, 0.10f, 0.10f, 1f));
            _hpFill = CreatePanel(hpBg.transform, "HpFill", Vector2.zero, Vector2.one, new Vector2(0f, 0.5f), Vector2.zero, Vector2.zero, new Color(0.88f, 0.20f, 0.16f, 1f)).GetComponent<Image>();
            _hpFill.type = Image.Type.Filled;
            _hpFill.fillMethod = Image.FillMethod.Horizontal;
            _hpText = CreateText(topBar.transform, "HP 100/100", 14, new Color(1f, 0.92f, 0.72f), TextAnchor.MiddleLeft, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(18f, -15f), new Vector2(170f, 20f));

            _livesText = CreateText(topBar.transform, "LIVES x3", 15, new Color(1f, 0.84f, 0.25f), TextAnchor.MiddleLeft, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(204f, 8f), new Vector2(120f, 24f));
            _shieldBadge = CreateText(topBar.transform, "[SHIELD]", 13, new Color(0.35f, 0.88f, 1f), TextAnchor.MiddleLeft, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(204f, -15f), new Vector2(120f, 20f));
            _shieldBadge.gameObject.SetActive(false);

            _weaponText = CreateText(topBar.transform, "WPN: M60 RIFLE [INF]", 15, new Color(0.95f, 0.95f, 0.90f), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 10f), new Vector2(280f, 24f));
            _grenadeText = CreateText(topBar.transform, "GRENADE x5", 13, new Color(0.60f, 0.92f, 0.45f), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -14f), new Vector2(220f, 20f));

            _scoreText = CreateText(topBar.transform, "1P 000000   HI 000000", 15, new Color(1f, 0.86f, 0.30f), TextAnchor.MiddleRight, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-18f, 10f), new Vector2(270f, 24f));
            _powText = CreateText(topBar.transform, "POW 0/3", 13, new Color(0.98f, 0.72f, 0.40f), TextAnchor.MiddleRight, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-18f, -14f), new Vector2(180f, 20f));

            // Status Banner
            _bannerText = CreateText(canvasGo.transform, "", 18, new Color(1f, 0.88f, 0.32f), TextAnchor.MiddleCenter, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -88f), new Vector2(680f, 34f));
            _bannerText.gameObject.SetActive(false);

            // Contextual Boss Health Bar (Bottom)
            _bossPanel = CreatePanel(canvasGo.transform, "BossPanel", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 20f), new Vector2(540f, 44f), new Color(0.10f, 0.05f, 0.05f, 0.88f));
            _bossNameText = CreateText(_bossPanel.transform, "BOSS", 14, new Color(1f, 0.82f, 0.24f), TextAnchor.MiddleCenter, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -11f), new Vector2(500f, 20f));
            GameObject bossBg = CreatePanel(_bossPanel.transform, "BossHpBg", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 8f), new Vector2(500f, 14f), new Color(0.28f, 0.08f, 0.08f, 1f));
            _bossFill = CreatePanel(bossBg.transform, "BossHpFill", Vector2.zero, Vector2.one, new Vector2(0f, 0.5f), Vector2.zero, Vector2.zero, new Color(0.96f, 0.28f, 0.14f, 1f)).GetComponent<Image>();
            _bossFill.type = Image.Type.Filled;
            _bossFill.fillMethod = Image.FillMethod.Horizontal;
            _bossPanel.SetActive(false);

            // Pause Panel
            _pausePanel = CreatePanel(canvasGo.transform, "PausePanel", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(400f, 320f), new Color(0.08f, 0.07f, 0.07f, 0.94f));
            CreateText(_pausePanel.transform, "PAUSED", 24, new Color(1f, 0.84f, 0.25f), TextAnchor.MiddleCenter, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -32f), new Vector2(320f, 36f));

            _masterSlider = CreateLabeledSlider(_pausePanel.transform, "MASTER VOL", -76f, 0.85f, OnVolumeChanged);
            _musicSlider = CreateLabeledSlider(_pausePanel.transform, "MUSIC VOL", -114f, 0.55f, OnVolumeChanged);
            _sfxSlider = CreateLabeledSlider(_pausePanel.transform, "SFX VOL", -152f, 0.85f, OnVolumeChanged);

            CreateButton(_pausePanel.transform, "RESUME", new Vector2(0f, -206f), new Vector2(220f, 34f), () => GameManager.EnsureInstance().TogglePause());
            CreateButton(_pausePanel.transform, "RESTART STAGE", new Vector2(0f, -246f), new Vector2(220f, 34f), () => GameManager.EnsureInstance().RestartCurrentStage());
            CreateButton(_pausePanel.transform, "MAIN MENU", new Vector2(0f, -286f), new Vector2(220f, 34f), () => GameManager.EnsureInstance().ReturnToMainMenu());
            _pausePanel.SetActive(false);

            // Stage Clear / Game Over Panel
            _endPanel = CreatePanel(canvasGo.transform, "EndPanel", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(460f, 290f), new Color(0.08f, 0.06f, 0.06f, 0.95f));
            _endTitle = CreateText(_endPanel.transform, "STAGE CLEAR", 22, new Color(1f, 0.84f, 0.25f), TextAnchor.MiddleCenter, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -38f), new Vector2(420f, 34f));
            _endBody = CreateText(_endPanel.transform, "", 15, Color.white, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 12f), new Vector2(400f, 110f));
            _nextStageBtn = CreateButton(_endPanel.transform, "NEXT STAGE", new Vector2(0f, -198f), new Vector2(220f, 36f), () => GameManager.EnsureInstance().LoadNextStage());
            _retryBtn = CreateButton(_endPanel.transform, "RETRY STAGE", new Vector2(0f, -198f), new Vector2(220f, 36f), () => GameManager.EnsureInstance().RestartCurrentStage());
            CreateButton(_endPanel.transform, "MAIN MENU", new Vector2(0f, -244f), new Vector2(220f, 34f), () => GameManager.EnsureInstance().ReturnToMainMenu());
            _endPanel.SetActive(false);
        }

        private void OnVolumeChanged(float _)
        {
            AudioManager.EnsureInstance().SetVolumes(_masterSlider.value, _musicSlider.value, _sfxSlider.value);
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

        private Text CreateText(Transform parent, string content, int fontSize, Color color, TextAnchor align, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size)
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
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = anchorMin;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return txt;
        }

        private Button CreateButton(Transform parent, string label, Vector2 anchoredPos, Vector2 size, UnityEngine.Events.UnityAction onClick)
        {
            GameObject go = CreatePanel(parent, $"Btn_{label}", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), anchoredPos, size, new Color(0.52f, 0.14f, 0.12f, 1f));
            Button btn = go.AddComponent<Button>();
            btn.onClick.AddListener(() =>
            {
                GameEvents.RaisePlaySfx(SfxType.UiClick);
                onClick?.Invoke();
            });
            Text t = CreateText(go.transform, label, 15, new Color(1f, 0.92f, 0.72f), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, size);
            t.raycastTarget = false;
            return btn;
        }

        private Slider CreateLabeledSlider(Transform parent, string label, float yPos, float initial, UnityEngine.Events.UnityAction<float> onChanged)
        {
            CreateText(parent, label, 13, Color.white, TextAnchor.MiddleLeft, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(28f, yPos), new Vector2(120f, 22f));
            GameObject sliderGo = CreatePanel(parent, $"Slider_{label}", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 0.5f), new Vector2(-28f, yPos), new Vector2(200f, 18f), new Color(0.22f, 0.22f, 0.22f, 1f));
            Slider s = sliderGo.AddComponent<Slider>();
            s.minValue = 0f;
            s.maxValue = 1f;
            s.value = initial;

            GameObject fill = CreatePanel(sliderGo.transform, "Fill", Vector2.zero, Vector2.one, new Vector2(0f, 0.5f), Vector2.zero, Vector2.zero, new Color(0.92f, 0.68f, 0.18f, 1f));
            s.fillRect = fill.GetComponent<RectTransform>();
            s.onValueChanged.AddListener(onChanged);
            return s;
        }
    }
}
