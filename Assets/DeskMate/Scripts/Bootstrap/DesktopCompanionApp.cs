using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DeskMate
{
    [DefaultExecutionOrder(-100)]
    public sealed class DesktopCompanionApp : MonoBehaviour
    {
        private SettingsManager settingsManager;
        private SoundManager soundManager;
        private BubbleTextManager bubbleTextManager;
        private DesktopNativeBridge desktopBridge;
        private CountdownView countdownView;
        private BubbleTextView bubbleTextView;
        private CharacterStateMachine characterStateMachine;
        private BehaviorEngine behaviorEngine;
        private ActivityClassifier activityClassifier;
        private FocusSessionEngine focusSessionEngine;
        private Transform characterTransform;
        private Camera companionCamera;
        private Text debugHitTestText;
        private Text debugStateText;
        private Toggle autoHitTestToggle;
        private Toggle alwaysOnTopToggle;
        [SerializeField] private Live2DCharacterConfig characterConfigOverride;
        private bool suppressDebugControlEvents;

        private bool started;

        private void Awake()
        {
            Initialize();
        }

        private void Update()
        {
            if (!started)
            {
                return;
            }

            focusSessionEngine.Tick(Time.deltaTime);
            DesktopInputStats stats = desktopBridge.GetInputStats();

            if (focusSessionEngine.State != FocusSessionState.Running)
            {
                if (activityClassifier.TryClassifyTyping(stats, Time.unscaledTime, out ActivityEvent typingEvent))
                {
                    behaviorEngine.Handle(typingEvent);
                    if (typingEvent.Type == ActivityEventType.TypingStarted)
                    {
                        ShowBubble("typing_started");
                    }
                }

                TryHandleMouseNear(stats);
            }

            UpdateDebugControls();
        }

        public void Initialize()
        {
            Initialize(ResolveCharacterConfig());
        }

        public void Initialize(Live2DCharacterConfig characterConfig)
        {
            characterConfigOverride = characterConfig;
            if (!isActiveAndEnabled)
            {
                return;
            }

            if (started)
            {
                return;
            }

            settingsManager = gameObject.AddComponent<SettingsManager>();
            soundManager = gameObject.AddComponent<SoundManager>();
            bubbleTextManager = gameObject.AddComponent<BubbleTextManager>();
            desktopBridge = gameObject.AddComponent<DesktopNativeBridge>();

            AppSettings settings = settingsManager.Load();
            soundManager.Configure(settings);

            companionCamera = EnsureCamera();
            characterStateMachine = new CharacterStateMachine();
            behaviorEngine = new BehaviorEngine(characterStateMachine);
            activityClassifier = new ActivityClassifier();
            focusSessionEngine = new FocusSessionEngine();

            CreateCharacter(characterConfig);
            CreateUi();
            WireFocusFlow();

            desktopBridge.SetTransparentWindow(true);
            desktopBridge.SetAlwaysOnTop(settings.alwaysOnTop);
            desktopBridge.SetClickThrough(settings.clickThroughEnabled);
            desktopBridge.SetAutomaticHitTest(settings.automaticHitTestEnabled, settings.GetDesktopHitTestMode());
            SyncDebugToggles();
            countdownView.SetVisible(false);

            started = true;
        }

        private Live2DCharacterConfig ResolveCharacterConfig()
        {
            return characterConfigOverride != null
                ? characterConfigOverride
                : Resources.Load<Live2DCharacterConfig>(Live2DCharacterConfig.ResourcesPath);
        }

        public void StartFocusSession(float durationSeconds)
        {
            focusSessionEngine.StartSession(durationSeconds);
        }

        public void HandleActivity(ActivityEventType eventType)
        {
            behaviorEngine.Handle(new ActivityEvent(eventType, Time.unscaledTime));

            switch (eventType)
            {
                case ActivityEventType.MouseHover:
                    ShowBubble("mouse_hover");
                    break;
                case ActivityEventType.MouseClick:
                    ShowBubble("mouse_click");
                    break;
                case ActivityEventType.DragStart:
                    ShowBubble("drag_start");
                    desktopBridge.StartDrag();
                    break;
                case ActivityEventType.DragEnd:
                    desktopBridge.EndDrag();
                    break;
            }
        }

        private void WireFocusFlow()
        {
            focusSessionEngine.Started += engine =>
            {
                soundManager.PlayEvent(SoundManager.FocusStartEvent);
                ShowBubble("focus_started");
                behaviorEngine.Handle(new ActivityEvent(ActivityEventType.FocusStarted, Time.unscaledTime));
                countdownView.SetVisible(true);
                countdownView.SetRemaining(engine.RemainingSeconds);
            };

            focusSessionEngine.Ticked += engine =>
            {
                countdownView.SetRemaining(engine.RemainingSeconds);
            };

            focusSessionEngine.Completed += engine =>
            {
                soundManager.PlayEvent(SoundManager.FocusEndEvent);
                ShowBubble("focus_completed");
                behaviorEngine.Handle(new ActivityEvent(ActivityEventType.FocusCompleted, Time.unscaledTime));
                countdownView.SetVisible(false);
            };
        }

        private void TryHandleMouseNear(DesktopInputStats stats)
        {
            if (companionCamera == null || characterTransform == null)
            {
                return;
            }

            Vector3 screenPosition = companionCamera.WorldToScreenPoint(characterTransform.position);
            bool near = ActivityClassifier.IsMouseNear(stats.MouseX, stats.MouseY, screenPosition.x, screenPosition.y, 160f);
            if (near && characterStateMachine.CurrentState == CharacterState.Idle)
            {
                behaviorEngine.Handle(new ActivityEvent(ActivityEventType.MouseNear, Time.unscaledTime));
            }
            else if (!near && characterStateMachine.CurrentState == CharacterState.WatchingMouse)
            {
                characterStateMachine.RequestState(CharacterState.Idle);
            }
        }

        private void ShowBubble(string lineId)
        {
            if (settingsManager.Current.showBubbleText)
            {
                bubbleTextManager.ShowLine(lineId);
            }
        }

        private Camera EnsureCamera()
        {
            Camera existing = Camera.main;
            if (existing != null)
            {
                ConfigureCamera(existing);
                return existing;
            }

            var cameraObject = new GameObject("DeskMate Camera");
            cameraObject.tag = "MainCamera";
            Camera camera = cameraObject.AddComponent<Camera>();
            ConfigureCamera(camera);
            return camera;
        }

        private static void ConfigureCamera(Camera camera)
        {
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0f, 0f, 0f, 0f);
            camera.allowHDR = false;
            camera.allowMSAA = false;
            camera.orthographic = true;
            camera.orthographicSize = 4.4f;
            camera.transform.position = new Vector3(0f, 0f, -10f);
        }

        private void CreateCharacter(Live2DCharacterConfig characterConfig)
        {
            var character = new GameObject("DeskMate Character");
            character.transform.SetParent(transform, false);
            character.transform.localPosition = new Vector3(0f, -0.9f, 0f);
            characterTransform = character.transform;

            var model = character.AddComponent<Live2DModelController>();
            ConfigureRealModel(characterConfig, character.transform, model);
            character.AddComponent<Live2DMotionController>();
            var live2DAdapter = character.AddComponent<Live2DCharacterAdapter>();
            live2DAdapter.Initialize(model);
            var characterController = character.AddComponent<DeskMateCharacterController>();
            characterController.Initialize(characterStateMachine);

            AttachInteractionController(model.VisualRoot, this);
        }

        private static void ConfigureRealModel(Live2DCharacterConfig characterConfig, Transform character, Live2DModelController model)
        {
            if (characterConfig == null ||
                !characterConfig.UseRealModel ||
                characterConfig.ModelPrefab == null ||
                characterConfig.AssetRegistry == null)
            {
                return;
            }

            GameObject modelInstance = Instantiate(characterConfig.ModelPrefab, character);
            modelInstance.name = characterConfig.ModelPrefab.name;
            modelInstance.transform.localPosition = characterConfig.LocalPosition;
            modelInstance.transform.localScale = characterConfig.LocalScale;

            Animator modelAnimator = modelInstance.GetComponentInChildren<Animator>(true);
            if (modelAnimator != null &&
                modelAnimator.runtimeAnimatorController == null &&
                characterConfig.AnimatorController != null)
            {
                modelAnimator.runtimeAnimatorController = characterConfig.AnimatorController;
            }

            Animation legacyAnimation = modelInstance.GetComponentInChildren<Animation>(true);
            model.Configure(characterConfig.AssetRegistry, modelInstance.transform, modelAnimator, legacyAnimation);

            if (characterConfig.AddDebugTester && character.GetComponent<Live2DDebugTester>() == null)
            {
                var debugTester = character.gameObject.AddComponent<Live2DDebugTester>();
                debugTester.Initialize(model);
            }
        }

        private static void AttachInteractionController(Transform visualRoot, DesktopCompanionApp app)
        {
            if (visualRoot == null)
            {
                return;
            }

            GameObject interactionObject = ResolveInteractionObject(visualRoot);
            var interaction = interactionObject.GetComponent<CharacterInteractionController>();
            if (interaction == null)
            {
                interaction = interactionObject.AddComponent<CharacterInteractionController>();
            }

            interaction.Initialize(app);
        }

        private static GameObject ResolveInteractionObject(Transform visualRoot)
        {
            if (visualRoot.GetComponent<Collider2D>() != null)
            {
                return visualRoot.gameObject;
            }

            Transform existingHitbox = visualRoot.Find("Interaction Hitbox");
            if (existingHitbox != null)
            {
                if (existingHitbox.GetComponent<Collider2D>() == null)
                {
                    var collider = existingHitbox.gameObject.AddComponent<BoxCollider2D>();
                    ConfigureInteractionCollider(collider, visualRoot);
                }

                return existingHitbox.gameObject;
            }

            var hitbox = new GameObject("Interaction Hitbox");
            hitbox.transform.SetParent(visualRoot, false);
            var hitboxCollider = hitbox.AddComponent<BoxCollider2D>();
            ConfigureInteractionCollider(hitboxCollider, visualRoot);
            return hitbox;
        }

        private static void ConfigureInteractionCollider(BoxCollider2D collider, Transform visualRoot)
        {
            if (TryCalculateLocalRendererBounds(visualRoot, out Bounds bounds))
            {
                collider.offset = new Vector2(bounds.center.x, bounds.center.y);
                collider.size = new Vector2(
                    Mathf.Max(bounds.size.x, 0.8f),
                    Mathf.Max(bounds.size.y, 1.2f));
                return;
            }

            collider.offset = new Vector2(0f, 1.35f);
            collider.size = new Vector2(2.2f, 3.4f);
        }

        private static bool TryCalculateLocalRendererBounds(Transform root, out Bounds localBounds)
        {
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            localBounds = new Bounds(Vector3.zero, Vector3.zero);
            bool hasBounds = false;

            foreach (Renderer renderer in renderers)
            {
                if (renderer == null || renderer.bounds.size == Vector3.zero)
                {
                    continue;
                }

                EncapsulateWorldBounds(root, renderer.bounds, ref localBounds, ref hasBounds);
            }

            return hasBounds;
        }

        private static void EncapsulateWorldBounds(Transform root, Bounds worldBounds, ref Bounds localBounds, ref bool hasBounds)
        {
            Vector3 min = worldBounds.min;
            Vector3 max = worldBounds.max;
            Vector3[] corners =
            {
                new Vector3(min.x, min.y, min.z),
                new Vector3(min.x, min.y, max.z),
                new Vector3(min.x, max.y, min.z),
                new Vector3(min.x, max.y, max.z),
                new Vector3(max.x, min.y, min.z),
                new Vector3(max.x, min.y, max.z),
                new Vector3(max.x, max.y, min.z),
                new Vector3(max.x, max.y, max.z)
            };

            foreach (Vector3 corner in corners)
            {
                Vector3 localCorner = root.InverseTransformPoint(corner);
                if (!hasBounds)
                {
                    localBounds = new Bounds(localCorner, Vector3.zero);
                    hasBounds = true;
                    continue;
                }

                localBounds.Encapsulate(localCorner);
            }
        }

        private void CreateUi()
        {
            EnsureEventSystem();

            var canvasObject = new GameObject("DeskMate UI");
            canvasObject.transform.SetParent(transform, false);

            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            canvasObject.AddComponent<CanvasScaler>();
            canvasObject.AddComponent<GraphicRaycaster>();

            countdownView = CreateTextView<CountdownView>(
                canvasObject.transform,
                "Countdown",
                new Vector2(0.5f, 1f),
                new Vector2(0f, -36f),
                new Vector2(220f, 48f),
                34f,
                TextAnchor.MiddleCenter,
                new Color(1f, 1f, 1f, 0.92f));

            bubbleTextView = CreateTextView<BubbleTextView>(
                canvasObject.transform,
                "Bubble",
                new Vector2(0.5f, 0.65f),
                new Vector2(0f, 0f),
                new Vector2(340f, 80f),
                25f,
                TextAnchor.MiddleCenter,
                new Color(0.16f, 0.12f, 0.2f, 1f));

            bubbleTextManager.Initialize(bubbleTextView);
            CreateDebugControls(canvasObject.transform);
        }

        private void CreateDebugControls(Transform parent)
        {
            var panel = new GameObject("Debug Controls");
            panel.transform.SetParent(parent, false);

            var rectTransform = panel.AddComponent<RectTransform>();
            rectTransform.anchorMin = new Vector2(0f, 1f);
            rectTransform.anchorMax = new Vector2(0f, 1f);
            rectTransform.pivot = new Vector2(0f, 1f);
            rectTransform.anchoredPosition = new Vector2(12f, -12f);
            rectTransform.sizeDelta = new Vector2(176f, 214f);

            var background = panel.AddComponent<Image>();
            background.color = new Color(0.08f, 0.09f, 0.11f, 0.82f);
            background.raycastTarget = true;

            float y = -14f;
            CreateDebugButton(panel.transform, "Start 25m", y, () => StartFocusSession(settingsManager.Current.focusDurationMinutes * 60f));
            y -= 34f;
            CreateDebugButton(panel.transform, "Start 10s", y, () => StartFocusSession(10f));
            y -= 38f;

            autoHitTestToggle = CreateDebugToggle(panel.transform, "Auto Hit Test", y, isOn =>
            {
                if (!suppressDebugControlEvents)
                {
                    desktopBridge.SetAutomaticHitTest(isOn, settingsManager.Current.GetDesktopHitTestMode());
                }
            });
            y -= 32f;

            alwaysOnTopToggle = CreateDebugToggle(panel.transform, "Always On Top", y, isOn =>
            {
                if (!suppressDebugControlEvents)
                {
                    desktopBridge.SetAlwaysOnTop(isOn);
                }
            });
            y -= 34f;

            debugHitTestText = CreateDebugText(panel.transform, "Hit Test Label", new Vector2(12f, y), new Vector2(152f, 22f), 13, TextAnchor.MiddleLeft, Color.white);
            y -= 24f;
            debugStateText = CreateDebugText(panel.transform, "State Label", new Vector2(12f, y), new Vector2(152f, 22f), 13, TextAnchor.MiddleLeft, Color.white);
        }

        private static void EnsureEventSystem()
        {
            if (EventSystem.current != null)
            {
                return;
            }

            var eventSystemObject = new GameObject("EventSystem");
            eventSystemObject.AddComponent<EventSystem>();
            eventSystemObject.AddComponent<StandaloneInputModule>();
        }

        private static void CreateDebugButton(Transform parent, string label, float y, UnityEngine.Events.UnityAction onClick)
        {
            var buttonObject = CreateDebugRect(parent, label, new Vector2(12f, y), new Vector2(152f, 28f));
            var image = buttonObject.AddComponent<Image>();
            image.color = new Color(0.22f, 0.24f, 0.29f, 0.96f);

            var button = buttonObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(onClick);

            CreateDebugText(buttonObject.transform, "Label", Vector2.zero, new Vector2(152f, 28f), 13, TextAnchor.MiddleCenter, Color.white);
            buttonObject.GetComponentInChildren<Text>().text = label;
        }

        private static Toggle CreateDebugToggle(Transform parent, string label, float y, UnityEngine.Events.UnityAction<bool> onValueChanged)
        {
            var toggleObject = CreateDebugRect(parent, label, new Vector2(12f, y), new Vector2(152f, 26f));
            var toggle = toggleObject.AddComponent<Toggle>();

            var boxObject = CreateDebugRect(toggleObject.transform, "Box", new Vector2(0f, -3f), new Vector2(20f, 20f));
            var box = boxObject.AddComponent<Image>();
            box.color = new Color(0.16f, 0.18f, 0.22f, 0.96f);
            toggle.targetGraphic = box;

            var checkObject = CreateDebugRect(boxObject.transform, "Check", Vector2.zero, new Vector2(14f, 14f));
            var check = checkObject.AddComponent<Image>();
            check.color = new Color(0.55f, 0.82f, 1f, 1f);
            toggle.graphic = check;

            var labelText = CreateDebugText(toggleObject.transform, "Label", new Vector2(28f, -2f), new Vector2(124f, 22f), 13, TextAnchor.MiddleLeft, Color.white);
            labelText.text = label;

            toggle.onValueChanged.AddListener(onValueChanged);
            return toggle;
        }

        private static Text CreateDebugText(Transform parent, string name, Vector2 anchoredPosition, Vector2 size, int fontSize, TextAnchor alignment, Color color)
        {
            var textObject = CreateDebugRect(parent, name, anchoredPosition, size);
            var text = textObject.AddComponent<Text>();
            text.text = string.Empty;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = color;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            return text;
        }

        private static GameObject CreateDebugRect(Transform parent, string name, Vector2 anchoredPosition, Vector2 size)
        {
            var rectObject = new GameObject(name);
            rectObject.transform.SetParent(parent, false);
            var rectTransform = rectObject.AddComponent<RectTransform>();
            rectTransform.anchorMin = new Vector2(0f, 1f);
            rectTransform.anchorMax = new Vector2(0f, 1f);
            rectTransform.pivot = new Vector2(0f, 1f);
            rectTransform.anchoredPosition = anchoredPosition;
            rectTransform.sizeDelta = size;
            return rectObject;
        }

        private void SyncDebugToggles()
        {
            suppressDebugControlEvents = true;
            if (autoHitTestToggle != null)
            {
                autoHitTestToggle.isOn = desktopBridge.IsAutomaticHitTestEnabled;
            }

            if (alwaysOnTopToggle != null)
            {
                alwaysOnTopToggle.isOn = desktopBridge.IsAlwaysOnTop;
            }

            suppressDebugControlEvents = false;
            UpdateDebugControls();
        }

        private void UpdateDebugControls()
        {
            if (debugHitTestText != null)
            {
                debugHitTestText.text = $"Hit Test: {desktopBridge.HitTestMode}";
            }

            if (debugStateText != null)
            {
                debugStateText.text = $"State: {characterStateMachine.CurrentState}";
            }
        }

        private static T CreateTextView<T>(
            Transform parent,
            string name,
            Vector2 anchor,
            Vector2 anchoredPosition,
            Vector2 size,
            float fontSize,
            TextAnchor alignment,
            Color color) where T : MonoBehaviour
        {
            var textObject = new GameObject(name);
            textObject.transform.SetParent(parent, false);

            var rectTransform = textObject.AddComponent<RectTransform>();
            rectTransform.anchorMin = anchor;
            rectTransform.anchorMax = anchor;
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.anchoredPosition = anchoredPosition;
            rectTransform.sizeDelta = size;

            var text = textObject.AddComponent<Text>();
            text.text = string.Empty;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = Mathf.RoundToInt(fontSize);
            text.alignment = alignment;
            text.color = color;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;

            return textObject.AddComponent<T>();
        }
    }
}
