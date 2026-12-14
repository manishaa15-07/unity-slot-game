using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Creates symbols, prefabs and the game scene from the art, and builds WebGL.</summary>
[InitializeOnLoad]
public static class ProjectBuilder
{
    private const string ScenePath = "Assets/Scenes/Game.unity";
    private static Font font;

    static ProjectBuilder()
    {
        EditorApplication.delayCall += () =>
        {
            if (!File.Exists(ScenePath) && !EditorApplication.isPlayingOrWillChangePlaymode) Build();
        };
    }

    [MenuItem("Slot Game/Rebuild Scene")]
    public static void Build()
    {
        Directory.CreateDirectory("Assets/Scenes");
        Directory.CreateDirectory("Assets/UI/Sprites");
        Directory.CreateDirectory("Assets/Prefabs/Symbols");
        AssetDatabase.Refresh();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        var canvas = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = 0.5f;
        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        var root = canvas.transform;

        Picture("Background", root, Art("bg_gradient"), 0, 0, 1600, 900);
        Picture("ReelBacks", root, Art("slot-machine5"), 0, 0, 816, 624);

        // Reel strips: C=cherry, B=bell, R=BAR, 7=seven. Weights 4/3/2/1.
        var seven = Symbol("Seven", "slot-symbol1", 100, 5);
        var cherry = Symbol("Cherry", "slot-symbol2", 6, 0);
        var bell = Symbol("Bell", "slot-symbol3", 10, 0);
        var bar = Symbol("Bar", "slot-symbol4", 25, 0);
        SymbolData[] strip = { cherry, bell, cherry, bar, cherry, bell, seven, cherry, bell, bar };

        var reels = new Reel[3];
        for (int i = 0; i < 3; i++)
        {
            var window = new GameObject("Reel" + (i + 1), typeof(RectTransform), typeof(RectMask2D), typeof(Reel));
            Place(window, root, -125 + 130 * i, -39, 108, 210);
            var cells = new Image[5];
            for (int c = 0; c < 5; c++) cells[c] = Picture("Cell" + c, window.transform, cherry.Sprite, 0, (c - 2) * 92, 88, 88);
            reels[i] = window.GetComponent<Reel>();
            Set(reels[i], "strip", strip);
            Set(reels[i], "cells", cells);
            PrefabUtility.SaveAsPrefabAssetAndConnect(window, $"Assets/Prefabs/Reel{i + 1}.prefab", InteractionMode.AutomatedAction);
        }

        Picture("Cabinet", root, Art("slot-machine4"), 0, 0, 816, 624);
        var lever = Picture("Lever", root, Art("slot-machine2"), 0, 0, 816, 624);
        var leverHit = Picture("LeverHit", root, null, 311, -119, 100, 280);
        leverHit.color = Color.clear;
        leverHit.raycastTarget = true;
        var leverButton = leverHit.gameObject.AddComponent<Button>();

        var panel = Crop("slot_machine_Middle_box", 47, 38, 564, 205, "Panel");
        Picture("BalancePanel", root, panel, -515, 150, 220, 100);
        var balance = Label(root, "", -515, 150, 220, 90, 28);
        Picture("BetPanel", root, panel, -515, 0, 130, 100);
        var bet = Label(root, "", -515, 0, 130, 90, 26);
        var betDown = SheetButton(root, "slot_machine_buttons-04", -602, 0, 56);
        var betUp = SheetButton(root, "slot_machine_buttons-03", -428, 0, 56);
        Picture("MessagePanel", root, panel, 0, -325, 620, 64);
        var message = Label(root, "Press SPIN, pull the lever or hit Space", 0, -325, 600, 60, 28);
        var spin = TextButton(root, "SPIN", panel, 515, 60, 200, 110, 44);
        var info = TextButton(root, "PAYTABLE", panel, 515, -80, 200, 70, 26);

        var popupArt = Crop("popup", 84, 72, 1562, 735, "Popup");
        var table = Popup(root, "Paytable", popupArt);
        Label(table.transform, "Match all three\nCherry  x6\nBell  x10\nBAR  x25\nSeven  x100 + 5 free spins", 0, 0, 600, 300, 32);
        var close = SheetButton(table.transform, "slot_machine_buttons-02", 310, 150, 64);

        var restart = Popup(root, "RestartPopup", popupArt);
        Label(restart.transform, "Out of credits. Play again?", 0, 70, 600, 80, 34);
        var yes = TextButton(restart.transform, "", Crop("Yes_No_Btn", 70, 83, 371, 142, "Yes"), -110, -60, 160, 62, 1);
        var no = TextButton(restart.transform, "", Crop("Yes_No_Btn", 548, 83, 371, 142, "No"), 110, -60, 160, 62, 1);

        var game = new GameObject("Game", typeof(AudioSource), typeof(SlotAudio), typeof(SlotMachine), typeof(SlotUI));
        var audio = game.GetComponent<SlotAudio>();
        foreach (var clip in new[] { "spin", "stop", "win" })
            Set(audio, clip, AssetDatabase.LoadAssetAtPath<AudioClip>($"Assets/Sounds/{clip}.wav"));
        var machine = game.GetComponent<SlotMachine>();
        Set(machine, "reels", reels);
        Set(machine, "sounds", audio);
        var ui = game.GetComponent<SlotUI>();
        string[] names = { "machine", "balanceText", "betText", "messageText", "spinButton", "leverButton", "betDown", "betUp",
            "infoButton", "closeInfo", "yesButton", "noButton", "paytable", "restartPopup", "lever", "leverUp", "leverDown" };
        Object[] values = { machine, balance, bet, message, spin, leverButton, betDown, betUp,
            info, close, yes, no, table, restart, lever, Art("slot-machine2"), Art("slot-machine3") };
        for (int i = 0; i < names.Length; i++) Set(ui, names[i], values[i]);

        table.SetActive(false);
        restart.SetActive(false);
        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
    }

    [MenuItem("Slot Game/Build WebGL")]
    public static void BuildWebGL()
    {
        if (!File.Exists(ScenePath)) Build();
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        BuildPipeline.BuildPlayer(EditorBuildSettings.scenes, "Build/WebGL", BuildTarget.WebGL, BuildOptions.None);
    }

    private static Sprite Art(string name) => AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Art/{name}.png");

    // x and y are measured from the top-left of the source image.
    private static Sprite Crop(string source, int x, int y, int w, int h, string name)
    {
        var path = $"Assets/UI/Sprites/{name}.asset";
        var existing = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (existing != null) return existing;
        var texture = Art(source).texture;
        var sprite = Sprite.Create(texture, new Rect(x, texture.height - y - h, w, h), new Vector2(0.5f, 0.5f));
        AssetDatabase.CreateAsset(sprite, path);
        return sprite;
    }

    private static SymbolData Symbol(string name, string art, int payout, int freeSpins)
    {
        var path = $"Assets/Prefabs/Symbols/{name}.asset";
        var data = AssetDatabase.LoadAssetAtPath<SymbolData>(path);
        if (data == null)
        {
            data = ScriptableObject.CreateInstance<SymbolData>();
            AssetDatabase.CreateAsset(data, path);
        }
        Set(data, "sprite", Art(art));
        var so = new SerializedObject(data);
        so.FindProperty("payout").intValue = payout;
        so.FindProperty("freeSpins").intValue = freeSpins;
        so.ApplyModifiedProperties();
        return data;
    }

    private static void Set(Object target, string field, Object value)
    {
        var so = new SerializedObject(target);
        so.FindProperty(field).objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void Set(Object target, string field, Object[] values)
    {
        var so = new SerializedObject(target);
        var array = so.FindProperty(field);
        array.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++) array.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void Place(GameObject go, Transform parent, float x, float y, float w, float h)
    {
        var rect = (RectTransform)go.transform;
        rect.SetParent(parent, false);
        rect.anchoredPosition = new Vector2(x, y);
        rect.sizeDelta = new Vector2(w, h);
    }

    private static Image Picture(string name, Transform parent, Sprite sprite, float x, float y, float w, float h)
    {
        var image = new GameObject(name, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        Place(image.gameObject, parent, x, y, w, h);
        image.sprite = sprite;
        image.raycastTarget = false;
        return image;
    }

    private static Text Label(Transform parent, string value, float x, float y, float w, float h, int size)
    {
        var text = new GameObject("Label", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
        Place(text.gameObject, parent, x, y, w, h);
        text.font = font;
        text.text = value;
        text.fontSize = size;
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = new Color(1f, 0.82f, 0.35f);
        text.raycastTarget = false;
        return text;
    }

    private static Button TextButton(Transform parent, string caption, Sprite sprite, float x, float y, float w, float h, int size)
    {
        var image = Picture(caption + "Button", parent, sprite, x, y, w, h);
        image.raycastTarget = true;
        var button = image.gameObject.AddComponent<Button>();
        if (caption != "") Label(image.transform, caption, 0, 0, w, h, size);
        return button;
    }

    // Sheets are 1 x 4: normal, hover, pressed, disabled.
    private static Button SheetButton(Transform parent, string sheet, float x, float y, float size)
    {
        var states = new Sprite[4];
        for (int i = 0; i < 4; i++) states[i] = Crop(sheet, 0, i * 256, 256, 256, sheet + "_" + i);
        var button = TextButton(parent, "", states[0], x, y, size, size, 1);
        button.transition = Selectable.Transition.SpriteSwap;
        button.spriteState = new SpriteState { highlightedSprite = states[1], pressedSprite = states[2], disabledSprite = states[3] };
        return button;
    }

    // Full-screen dimmer that blocks clicks, with the popup art on top.
    private static GameObject Popup(Transform root, string name, Sprite art)
    {
        var dim = Picture(name, root, null, 0, 0, 1600, 900);
        dim.color = new Color(0, 0, 0, 0.7f);
        dim.raycastTarget = true;
        Picture("Window", dim.transform, art, 0, 0, 760, 380);
        return dim.gameObject;
    }
}
