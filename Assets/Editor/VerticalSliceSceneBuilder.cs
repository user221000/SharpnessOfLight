using System.IO;
using SharpnessOfLight.Client.Api;
using SharpnessOfLight.Client.Camera;
using SharpnessOfLight.Client.Config;
using SharpnessOfLight.Client.Gameplay;
using SharpnessOfLight.Client.Input;
using SharpnessOfLight.Client.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SharpnessOfLight.Client.Editor
{
    public static class VerticalSliceSceneBuilder
    {
        private const string ConfigPath = "Assets/Config/VerticalSliceConfig.asset";
        private const string ScenePath = "Assets/Scenes/PrototypeArena.unity";
        private const string MenuPath = "Sharpness of Light/Build Vertical Slice Scene";

        [MenuItem(MenuPath)]
        public static void BuildVerticalSliceScene()
        {
            VerticalSliceConfig config = GetOrCreateConfig();
            int groundLayer = EnsureLayer(config.GroundLayerName);
            LayerMask groundMask = 1 << groundLayer;

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "PrototypeArena";

            GameObject ground = CreateGround(config, groundLayer);
            GameObject player = CreateChampion("PlayerChampion", config.PlayerSpawn, config.PlayerColor);
            GameObject target = CreateChampion("TargetChampion", config.TargetSpawn, config.TargetColor);
            GameObject cameraObject = CreateCamera(config, player.transform);
            GameObject inputObject = new("ClientInput");
            ClientInputRouter inputRouter = inputObject.AddComponent<ClientInputRouter>();

            GameObject apiObject = new("CombatApi");
            CombatApiClient apiClient = apiObject.AddComponent<CombatApiClient>();
            apiClient.Configure(config);

            ClickToMoveController moveController = player.AddComponent<ClickToMoveController>();
            moveController.Configure(config, inputRouter, cameraObject.GetComponent<UnityEngine.Camera>(), groundMask);

            IsometricCameraController cameraController = cameraObject.GetComponent<IsometricCameraController>();
            cameraController.Configure(config, inputRouter, player.transform);

            GameObject canvas = CreateCanvas();
            ChampionHealthBar playerHealthBar = CreateHealthBar(canvas.transform, "PlayerHealthBar", config.HealthColor);
            ChampionHealthBar targetHealthBar = CreateHealthBar(canvas.transform, "TargetHealthBar", config.HealthColor);
            AbilityCooldownHud abilityHud = CreateAbilityHud(canvas.transform, config.CooldownColor);

            playerHealthBar.Configure(player.transform, cameraObject.GetComponent<UnityEngine.Camera>());
            targetHealthBar.Configure(target.transform, cameraObject.GetComponent<UnityEngine.Camera>());

            GameObject bootstrapObject = new("VerticalSliceBootstrap");
            VerticalSliceBootstrap bootstrap = bootstrapObject.AddComponent<VerticalSliceBootstrap>();
            SerializedObject serializedBootstrap = new(bootstrap);
            SetObject(serializedBootstrap, "config", config);
            SetObject(serializedBootstrap, "apiClient", apiClient);
            SetObject(serializedBootstrap, "inputRouter", inputRouter);
            SetObject(serializedBootstrap, "cameraController", cameraController);
            SetObject(serializedBootstrap, "moveController", moveController);
            SetObject(serializedBootstrap, "playerChampion", player.transform);
            SetObject(serializedBootstrap, "targetChampion", target.transform);
            SetObject(serializedBootstrap, "playerHealthBar", playerHealthBar);
            SetObject(serializedBootstrap, "targetHealthBar", targetHealthBar);
            SetObject(serializedBootstrap, "primaryAbilityHud", abilityHud);
            SetObject(serializedBootstrap, "sceneCamera", cameraObject.GetComponent<UnityEngine.Camera>());
            serializedBootstrap.FindProperty("groundMask").intValue = groundMask.value;
            serializedBootstrap.ApplyModifiedPropertiesWithoutUndo();

            _ = ground;
            RenderSettings.ambientLight = new Color(0.55f, 0.58f, 0.62f);
            CreateLight();

            Directory.CreateDirectory("Assets/Scenes");
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"Built vertical slice scene at {ScenePath}");
        }

        private static VerticalSliceConfig GetOrCreateConfig()
        {
            Directory.CreateDirectory("Assets/Config");
            VerticalSliceConfig config = AssetDatabase.LoadAssetAtPath<VerticalSliceConfig>(ConfigPath);

            if (config != null)
            {
                return config;
            }

            config = ScriptableObject.CreateInstance<VerticalSliceConfig>();
            AssetDatabase.CreateAsset(config, ConfigPath);
            AssetDatabase.SaveAssets();

            return config;
        }

        private static GameObject CreateGround(VerticalSliceConfig config, int groundLayer)
        {
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Ground";
            ground.layer = groundLayer;
            ground.transform.position = Vector3.zero;
            ground.transform.localScale = new Vector3(config.ArenaSize.x, 0.1f, config.ArenaSize.y);
            ground.GetComponent<Renderer>().sharedMaterial = CreateMaterial("GroundMaterial", config.GroundColor);

            return ground;
        }

        private static GameObject CreateChampion(string name, Vector3 position, Color color)
        {
            GameObject champion = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            champion.name = name;
            champion.transform.position = position;
            champion.GetComponent<Renderer>().sharedMaterial = CreateMaterial($"{name}Material", color);

            return champion;
        }

        private static GameObject CreateCamera(VerticalSliceConfig config, Transform target)
        {
            GameObject cameraObject = new("IsometricCamera");
            UnityEngine.Camera camera = cameraObject.AddComponent<UnityEngine.Camera>();
            camera.orthographic = true;
            camera.orthographicSize = config.DefaultZoom;
            cameraObject.transform.position = target.position + config.CameraOffset;
            cameraObject.transform.rotation = config.CameraRotation;
            cameraObject.AddComponent<IsometricCameraController>();
            cameraObject.tag = "MainCamera";

            return cameraObject;
        }

        private static void CreateLight()
        {
            GameObject lightObject = new("Sun");
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.25f;
            lightObject.transform.rotation = Quaternion.Euler(45f, -35f, 0f);
        }

        private static GameObject CreateCanvas()
        {
            GameObject canvasObject = new("HUDCanvas");
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.AddComponent<CanvasScaler>();
            canvasObject.AddComponent<GraphicRaycaster>();

            return canvasObject;
        }

        private static ChampionHealthBar CreateHealthBar(Transform parent, string name, Color fillColor)
        {
            GameObject root = new(name);
            root.transform.SetParent(parent, false);
            RectTransform rect = root.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(120f, 24f);

            GameObject background = CreateUiImage("Background", root.transform, new Color(0f, 0f, 0f, 0.75f));
            RectTransform backgroundRect = background.GetComponent<RectTransform>();
            backgroundRect.anchorMin = Vector2.zero;
            backgroundRect.anchorMax = Vector2.one;
            backgroundRect.offsetMin = Vector2.zero;
            backgroundRect.offsetMax = Vector2.zero;

            GameObject fill = CreateUiImage("Fill", root.transform, fillColor);
            RectTransform fillRect = fill.GetComponent<RectTransform>();
            fillRect.anchorMin = new Vector2(0f, 0f);
            fillRect.anchorMax = new Vector2(1f, 1f);
            fillRect.offsetMin = new Vector2(3f, 3f);
            fillRect.offsetMax = new Vector2(-3f, -3f);
            Image fillImage = fill.GetComponent<Image>();
            fillImage.type = Image.Type.Filled;
            fillImage.fillMethod = Image.FillMethod.Horizontal;

            GameObject textObject = new("Name");
            textObject.transform.SetParent(root.transform, false);
            Text text = textObject.AddComponent<Text>();
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 11;
            RectTransform textRect = textObject.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            ChampionHealthBar healthBar = root.AddComponent<ChampionHealthBar>();
            SerializedObject serialized = new(healthBar);
            SetObject(serialized, "fillImage", fillImage);
            SetObject(serialized, "nameText", text);
            serialized.ApplyModifiedPropertiesWithoutUndo();

            return healthBar;
        }

        private static AbilityCooldownHud CreateAbilityHud(Transform parent, Color fillColor)
        {
            GameObject root = new("PrimaryAbilityHud");
            root.transform.SetParent(parent, false);
            RectTransform rect = root.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(0.5f, 0f);
            rect.anchoredPosition = new Vector2(0f, 70f);
            rect.sizeDelta = new Vector2(64f, 64f);

            GameObject background = CreateUiImage("Background", root.transform, new Color(0f, 0f, 0f, 0.75f));
            RectTransform backgroundRect = background.GetComponent<RectTransform>();
            backgroundRect.anchorMin = Vector2.zero;
            backgroundRect.anchorMax = Vector2.one;
            backgroundRect.offsetMin = Vector2.zero;
            backgroundRect.offsetMax = Vector2.zero;

            GameObject fill = CreateUiImage("CooldownFill", root.transform, fillColor);
            RectTransform fillRect = fill.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = new Vector2(4f, 4f);
            fillRect.offsetMax = new Vector2(-4f, -4f);
            Image fillImage = fill.GetComponent<Image>();
            fillImage.type = Image.Type.Filled;
            fillImage.fillMethod = Image.FillMethod.Radial360;
            fillImage.fillAmount = 0f;

            GameObject textObject = new("CooldownText");
            textObject.transform.SetParent(root.transform, false);
            Text text = textObject.AddComponent<Text>();
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 22;
            RectTransform textRect = textObject.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            AbilityCooldownHud hud = root.AddComponent<AbilityCooldownHud>();
            SerializedObject serialized = new(hud);
            SetObject(serialized, "cooldownFill", fillImage);
            SetObject(serialized, "cooldownText", text);
            serialized.ApplyModifiedPropertiesWithoutUndo();

            return hud;
        }

        private static GameObject CreateUiImage(string name, Transform parent, Color color)
        {
            GameObject gameObject = new(name);
            gameObject.transform.SetParent(parent, false);
            Image image = gameObject.AddComponent<Image>();
            image.color = color;

            return gameObject;
        }

        private static Material CreateMaterial(string name, Color color)
        {
            Material material = new(Shader.Find("Universal Render Pipeline/Lit"));
            material.name = name;
            material.color = color;

            return material;
        }

        private static int EnsureLayer(string layerName)
        {
            for (int index = 0; index < 32; index++)
            {
                if (LayerMask.LayerToName(index) == layerName)
                {
                    return index;
                }
            }

            SerializedObject tagManager = new(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty layers = tagManager.FindProperty("layers");

            for (int index = 8; index < layers.arraySize; index++)
            {
                SerializedProperty layer = layers.GetArrayElementAtIndex(index);

                if (!string.IsNullOrEmpty(layer.stringValue))
                {
                    continue;
                }

                layer.stringValue = layerName;
                tagManager.ApplyModifiedPropertiesWithoutUndo();
                return index;
            }

            return 0;
        }

        private static void SetObject(SerializedObject serializedObject, string propertyName, Object value)
        {
            SerializedProperty property = serializedObject.FindProperty(propertyName);

            if (property != null)
            {
                property.objectReferenceValue = value;
            }
        }
    }
}
