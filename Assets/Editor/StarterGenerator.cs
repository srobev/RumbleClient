#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEditor.SceneManagement;

public static class StarterGenerator
{
    [MenuItem("Tools/WarRumble/Generate Starter UI")]
    public static void Generate()
    {
        // Ensure TextMeshPro is imported
        TMP_Settings settings = Resources.Load<TMP_Settings>("TMP Settings");

        // Create MenuButton prefab
        var prefabDir = "Assets/Prefabs";
        AssetDatabase.CreateFolder("Assets", "Prefabs");
        var menuButtonGO = new GameObject("MenuButton", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button), typeof(MenuButton));
        var iconGO = new GameObject("Icon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        var labelGO = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        iconGO.transform.SetParent(menuButtonGO.transform);
        labelGO.transform.SetParent(menuButtonGO.transform);
        var label = labelGO.GetComponent<TextMeshProUGUI>();
        label.text = "Button";
        label.alignment = TextAlignmentOptions.Center;
        var btnPath = prefabDir + "/MenuButton.prefab";
        PrefabUtility.SaveAsPrefabAsset(menuButtonGO, btnPath);
        GameObject.DestroyImmediate(menuButtonGO);

        // Create App scene
        var appScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var appGO = new GameObject("App", typeof(NetworkSession));
        EditorSceneManager.SaveScene(appScene, "Assets/Scenes/App.unity");

        // Create Login scene
        var loginScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        BuildLoginScene();
        EditorSceneManager.SaveScene(loginScene, "Assets/Scenes/Login.unity");

        // Create Home scene
        var homeScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        BuildHomeScene();
        EditorSceneManager.SaveScene(homeScene, "Assets/Scenes/Home.unity");

        EditorUtility.DisplayDialog("WarRumble", "Starter scenes & prefab generated under Assets/Scenes and Assets/Prefabs.", "OK");
    }

    private static GameObject MakeCanvas()
    {
        var canvasGO = new GameObject("UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        Object.Instantiate(new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem), typeof(UnityEngine.EventSystems.StandaloneInputModule)));
        return canvasGO;
    }

    private static void BuildLoginScene()
    {
        var canvas = MakeCanvas();
        var panel = new GameObject("LoginPanel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvas.transform);
        var rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.1f, 0.3f);
        rect.anchorMax = new Vector2(0.9f, 0.7f);
        rect.offsetMin = rect.offsetMax = Vector2.zero;

        TMP_InputField user = MakeTMPInput("Username", panel.transform);
        TMP_InputField pass = MakeTMPInput("Password", panel.transform);
        pass.contentType = TMP_InputField.ContentType.Password;

        var loginBtn = MakeButton("Login", panel.transform);
        var errorText = MakeTMPText("ErrorText", panel.transform);
        errorText.color = Color.red;

        // Layout roughly
        var y = 0f;
        PositionRect(user.GetComponent<RectTransform>(), 0, 0.25f, 1, 0.65f);
        PositionRect(pass.GetComponent<RectTransform>(), 0, 0.05f, 1, 0.45f);
        PositionRect(loginBtn.GetComponent<RectTransform>(), 0.25f, 0.0f, 0.75f, 0.1f);
        PositionRect(errorText.GetComponent<RectTransform>(), 0.05f, 0.85f, 0.95f, 0.95f);

        var ctrl = panel.AddComponent<LoginController>();
        ctrl.GetType().GetField("usernameInput", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(ctrl, user);
        ctrl.GetType().GetField("passwordInput", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(ctrl, pass);
        ctrl.GetType().GetField("loginButton", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(ctrl, loginBtn.GetComponent<Button>());
        ctrl.GetType().GetField("errorText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(ctrl, errorText);
    }

    private static void BuildHomeScene()
    {
        var canvas = MakeCanvas();

        var homeGO = new GameObject("Home", typeof(HomeScreenController));
        homeGO.transform.SetParent(canvas.transform);

        // TopBar
        var topBar = new GameObject("TopBar", typeof(RectTransform), typeof(Image));
        topBar.transform.SetParent(homeGO.transform);
        PositionRect(topBar.GetComponent<RectTransform>(), 0, 0.9f, 1, 1);

        var avatar = new GameObject("Avatar", typeof(RectTransform), typeof(Image), typeof(Button));
        avatar.transform.SetParent(topBar.transform);
        PositionRect(avatar.GetComponent<RectTransform>(), 0.02f, 0.1f, 0.12f, 0.9f);

        var playerName = MakeTMPText("PlayerName", topBar.transform);
        playerName.text = "Player";
        PositionRect(playerName.GetComponent<RectTransform>(), 0.14f, 0.2f, 0.5f, 0.8f);

        var goldText = MakeTMPText("Gold", topBar.transform);
        goldText.text = "1234";
        PositionRect(goldText.GetComponent<RectTransform>(), 0.8f, 0.2f, 0.95f, 0.8f);

        var settingsBtn = MakeButton("Settings", topBar.transform);
        PositionRect(settingsBtn.GetComponent<RectTransform>(), 0.92f, 0.2f, 0.99f, 0.8f);

        // Banner
        var banner = new GameObject("HeroBanner", typeof(RectTransform), typeof(Image));
        banner.transform.SetParent(homeGO.transform);
        PositionRect(banner.GetComponent<RectTransform>(), 0.05f, 0.68f, 0.95f, 0.88f);

        // News
        var news = MakeTMPText("NewsTicker", homeGO.transform);
        news.text = "Season 5 begins! • New mini: Footie Elite • Double gold weekend";
        PositionRect(news.GetComponent<RectTransform>(), 0.05f, 0.62f, 0.95f, 0.67f);

        // Menu Grid (simple vertical buttons)
        var play = CreateMenuButtonInstance("Play", homeGO.transform, new Vector2(0.1f, 0.5f), new Vector2(0.9f, 0.56f));
        var armies = CreateMenuButtonInstance("Armies", homeGO.transform, new Vector2(0.1f, 0.42f), new Vector2(0.9f, 0.48f));
        var decks = CreateMenuButtonInstance("Decks", homeGO.transform, new Vector2(0.1f, 0.34f), new Vector2(0.9f, 0.40f));
        var shop = CreateMenuButtonInstance("Shop", homeGO.transform, new Vector2(0.1f, 0.26f), new Vector2(0.9f, 0.32f));
        var replays = CreateMenuButtonInstance("Replays", homeGO.transform, new Vector2(0.1f, 0.18f), new Vector2(0.9f, 0.24f));

        // Bind fields on HomeScreenController via reflection for convenience
        var ctrl = homeGO.GetComponent<HomeScreenController>();
        ctrl.GetType().GetField("avatar", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(ctrl, avatar.GetComponent<Image>());
        ctrl.GetType().GetField("playerName", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(ctrl, playerName);
        ctrl.GetType().GetField("goldText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(ctrl, goldText);
        ctrl.GetType().GetField("settingsBtn", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(ctrl, settingsBtn.GetComponent<Button>());
        ctrl.GetType().GetField("heroBanner", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(ctrl, banner.GetComponent<Image>());
        ctrl.GetType().GetField("newsText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(ctrl, news);
        ctrl.GetType().GetField("playBtn", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(ctrl, play.GetComponent<MenuButton>());
        ctrl.GetType().GetField("armiesBtn", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(ctrl, armies.GetComponent<MenuButton>());
        ctrl.GetType().GetField("decksBtn", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(ctrl, decks.GetComponent<MenuButton>());
        ctrl.GetType().GetField("shopBtn", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(ctrl, shop.GetComponent<MenuButton>());
        ctrl.GetType().GetField("replaysBtn", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .SetValue(ctrl, replays.GetComponent<MenuButton>());
    }

    private static TMP_InputField MakeTMPInput(string name, Transform parent) {
        var go = new GameObject(name, typeof(RectTransform), typeof(TMP_InputField), typeof(TextMeshProUGUI), typeof(Image));
        go.transform.SetParent(parent);
        var text = go.GetComponent<TextMeshProUGUI>();
        text.text = "";
        var input = go.GetComponent<TMP_InputField>();
        input.textComponent = text;
        return input;
    }

    private static TMP_Text MakeTMPText(string name, Transform parent) {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent);
        var text = go.GetComponent<TextMeshProUGUI>();
        text.text = name;
        text.alignment = TextAlignmentOptions.Center;
        return text;
    }

    private static GameObject MakeButton(string name, Transform parent) {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent);
        var label = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        label.transform.SetParent(go.transform);
        var txt = label.GetComponent<TextMeshProUGUI>();
        txt.text = name;
        txt.alignment = TextAlignmentOptions.Center;
        PositionRect(label.GetComponent<RectTransform>(), 0, 0, 1, 1);
        return go;
    }

    private static void PositionRect(RectTransform rt, float xmin, float ymin, float xmax, float ymax) {
        rt.anchorMin = new Vector2(xmin, ymin);
        rt.anchorMax = new Vector2(xmax, ymax);
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    private static GameObject CreateMenuButtonInstance(string label, Transform parent, Vector2 min, Vector2 max) {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/MenuButton.prefab");
        var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        inst.name = "MenuButton_" + label;
        inst.transform.SetParent(parent);
        PositionRect(inst.GetComponent<RectTransform>(), min.x, min.y, max.x, max.y);
        var labelGO = inst.transform.Find("Label").GetComponent<TextMeshProUGUI>();
        labelGO.text = label;
        return inst;
    }
}
#endif
