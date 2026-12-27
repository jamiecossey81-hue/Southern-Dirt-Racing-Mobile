using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>Creates a self-contained greybox dirt-racing test scene at runtime.</summary>
public class RacingBootstrap : MonoBehaviour
{
    public enum CarClass { HobbyStock, StreetStock, PureStock, Modified, CarsTour, LateModel }
    [SerializeField] private CarClass startingClass = CarClass.Modified;
    [SerializeField] private bool spawnOpponent = true;

    private Material MakeMat(Color c, float metallic = 0f, float smooth = 0.25f)
    {
        Shader s = Shader.Find("Universal Render Pipeline/Lit");
        if (s == null) s = Shader.Find("Standard");
        var m = new Material(s); m.color = c;
        if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metallic);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smooth);
        return m;
    }

    private void Start()
    {
        Application.targetFrameRate = 60;
        QualitySettings.vSyncCount = 0;
        BuildLighting(); BuildTrack();
        var car = BuildCar(new Vector3(0, 0.65f, -5), Quaternion.identity, new Color(0.72f, 0.035f, 0.025f), true);
        var cam = new GameObject("Chase Camera").AddComponent<ChaseCamera>();
        cam.target = car.transform;
        if (spawnOpponent) BuildCar(new Vector3(3.2f, 0.65f, -12), Quaternion.identity, new Color(0.06f, 0.18f, 0.75f), false);
        BuildUI(car.GetComponent<MobileRaceCar>());
    }

    private void BuildLighting()
    {
        RenderSettings.ambientLight = new Color(0.48f, 0.48f, 0.52f);
        var sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional; sun.intensity = 1.15f; sun.transform.rotation = Quaternion.Euler(48, -32, 0);
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane); ground.name = "Dirt Infield";
        ground.transform.localScale = new Vector3(18, 1, 18); ground.GetComponent<Renderer>().material = MakeMat(new Color(0.31f, 0.22f, 0.14f));
    }

    private void BuildTrack()
    {
        var dirt = MakeMat(new Color(0.39f, 0.27f, 0.17f));
        var wall = MakeMat(new Color(0.78f, 0.78f, 0.74f));
        // Oval approximated by two straights and semicircular end segments.
        CreateTrackSlab("Oval Racing Surface", new Vector3(0, 0.02f, 0), new Vector3(52, 0.18f, 92), dirt);
        CreateWall(new Vector3(-27, 0.8f, 0), new Vector3(0.8f, 1.6f, 90), wall);
        CreateWall(new Vector3(27, 0.8f, 0), new Vector3(0.8f, 1.6f, 90), wall);
        CreateWall(new Vector3(0, 0.8f, 46), new Vector3(54, 1.6f, 0.8f), wall);
        CreateWall(new Vector3(0, 0.8f, -46), new Vector3(54, 1.6f, 0.8f), wall);
        // Inner apron boundary markers.
        var marker = MakeMat(new Color(0.88f, 0.78f, 0.56f));
        for (int z = -38; z <= 38; z += 8)
        {
            CreateWall(new Vector3(-12, 0.18f, z), new Vector3(0.22f, 0.35f, 3.2f), marker);
            CreateWall(new Vector3(12, 0.18f, z), new Vector3(0.22f, 0.35f, 3.2f), marker);
        }
    }

    private void CreateTrackSlab(string n, Vector3 p, Vector3 scale, Material m)
    { var o = GameObject.CreatePrimitive(PrimitiveType.Cube); o.name = n; o.transform.position = p; o.transform.localScale = scale; o.GetComponent<Renderer>().material = m; }
    private void CreateWall(Vector3 p, Vector3 scale, Material m)
    { var o = GameObject.CreatePrimitive(PrimitiveType.Cube); o.name = "Track Wall / Marker"; o.transform.position = p; o.transform.localScale = scale; o.GetComponent<Renderer>().material = m; }

    private GameObject BuildCar(Vector3 pos, Quaternion rot, Color paint, bool player)
    {
        var root = new GameObject(player ? "Player Dirt Modified" : "AI Dirt Modified"); root.transform.SetPositionAndRotation(pos, rot);
        var bodyMat = MakeMat(paint, 0.25f, 0.42f); var dark = MakeMat(new Color(0.035f, 0.035f, 0.04f), 0.1f); var glass = MakeMat(new Color(0.07f, 0.12f, 0.15f), 0.35f, 0.75f);
        var rb = root.AddComponent<Rigidbody>(); rb.mass = 1250; rb.drag = 0.025f; rb.angularDrag = 1.1f; rb.centerOfMass = new Vector3(0, -0.25f, 0);
        MakePart(root.transform, "Lower Chassis", new Vector3(0, 0.12f, 0), new Vector3(1.75f, 0.35f, 3.35f), bodyMat);
        MakePart(root.transform, "Sculpted Main Body Blockout", new Vector3(0, 0.55f, -0.05f), new Vector3(1.95f, 0.62f, 2.65f), bodyMat);
        MakePart(root.transform, "Roof", new Vector3(0, 1.15f, 0.25f), new Vector3(1.25f, 0.12f, 1.2f), bodyMat);
        MakePart(root.transform, "Windshield Blockout", new Vector3(0, 0.91f, 1.05f), new Vector3(1.35f, 0.43f, 0.08f), glass);
        MakePart(root.transform, "Rear Spoiler", new Vector3(0, 0.98f, -1.72f), new Vector3(2.15f, 0.12f, 0.65f), dark);
        MakePart(root.transform, "Front Nose", new Vector3(0, 0.36f, 1.82f), new Vector3(1.65f, 0.3f, 0.62f), bodyMat);
        for (int side = -1; side <= 1; side += 2)
        {
            MakePart(root.transform, "Side Panel", new Vector3(side * 0.99f, 0.35f, -0.05f), new Vector3(0.09f, 0.55f, 2.5f), bodyMat);
            MakePart(root.transform, "Roll Cage Bar", new Vector3(side * 0.57f, 1.0f, 0.2f), new Vector3(0.07f, 0.9f, 0.07f), dark).transform.localRotation = Quaternion.Euler(0, 0, side * -18);
        }
        var wheels = new WheelCollider[4];
        Vector3[] wp = { new(-0.98f, 0.05f, 1.15f), new(0.98f, 0.05f, 1.15f), new(-0.98f, 0.05f, -1.15f), new(0.98f, 0.05f, -1.15f) };
        for (int i = 0; i < 4; i++)
        {
            var w = new GameObject("WheelCollider " + i); w.transform.SetParent(root.transform, false); w.transform.localPosition = wp[i];
            var wc = w.AddComponent<WheelCollider>(); wc.radius = 0.42f; wc.mass = 22; wc.suspensionDistance = 0.22f; wc.forceAppPointDistance = 0.12f;
            var spring = wc.suspensionSpring; spring.spring = 32000; spring.damper = 4200; spring.targetPosition = 0.48f; wc.suspensionSpring = spring;
            var tire = new WheelFrictionCurve { extremumSlip = 0.38f, extremumValue = 1.0f, asymptoteSlip = 0.8f, asymptoteValue = 0.72f, stiffness = 1.25f };
            wc.forwardFriction = tire; wc.sidewaysFriction = tire; wheels[i] = wc;
            var visual = GameObject.CreatePrimitive(PrimitiveType.Cylinder); visual.name = "Tire Visual"; visual.transform.SetParent(root.transform, false); visual.transform.localPosition = wp[i]; visual.transform.localRotation = Quaternion.Euler(0, 0, 90); visual.transform.localScale = new Vector3(0.84f, 0.22f, 0.84f); visual.GetComponent<Renderer>().material = dark; Destroy(visual.GetComponent<Collider>());
        }
        if (player) { var controller = root.AddComponent<MobileRaceCar>(); controller.wheels = wheels; controller.body = rb; }
        else root.AddComponent<SimpleOvalAI>();
        return root;
    }

    private GameObject MakePart(Transform parent, string name, Vector3 localPos, Vector3 scale, Material mat)
    { var o = GameObject.CreatePrimitive(PrimitiveType.Cube); o.name = name; o.transform.SetParent(parent, false); o.transform.localPosition = localPos; o.transform.localScale = scale; o.GetComponent<Renderer>().material = mat; Destroy(o.GetComponent<Collider>()); return o; }

    private void BuildUI(MobileRaceCar car)
    {
        var canvasGO = new GameObject("Mobile HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGO.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.GetComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        AddLabel(canvas.transform, "SOUTHERN DIRT RACING  |  TEST SESSION", new Vector2(0.5f, 0.95f), new Vector2(600, 50), 22);
        AddLabel(canvas.transform, "WASD / ARROWS  •  TOUCH BUTTONS  •  GREYBOX TEST", new Vector2(0.5f, 0.90f), new Vector2(650, 36), 14);
        AddButton(canvas.transform, "LEFT", new Vector2(0.10f, 0.14f), new Vector2(130, 100), () => car.SetTouchSteer(-1));
        AddButton(canvas.transform, "RIGHT", new Vector2(0.25f, 0.14f), new Vector2(130, 100), () => car.SetTouchSteer(1));
        AddButton(canvas.transform, "THROTTLE", new Vector2(0.88f, 0.18f), new Vector2(150, 110), () => car.SetTouchThrottle(true));
        AddButton(canvas.transform, "BRAKE / REV", new Vector2(0.72f, 0.12f), new Vector2(140, 90), () => car.SetTouchBrake(true));
    }

    private void AddLabel(Transform parent, string text, Vector2 anchor, Vector2 size, int fontSize)
    { var go = new GameObject("Label", typeof(Text)); go.transform.SetParent(parent, false); var r = go.GetComponent<RectTransform>(); r.anchorMin = r.anchorMax = anchor; r.sizeDelta = size; r.anchoredPosition = Vector2.zero; var t = go.GetComponent<Text>(); t.text = text; t.alignment = TextAnchor.MiddleCenter; t.font = Resources.GetBuiltinResource<Font>("Arial.ttf"); t.fontSize = fontSize; t.color = Color.white; }

    private void AddButton(Transform parent, string label, Vector2 anchor, Vector2 size, System.Action action)
    { var go = new GameObject(label, typeof(Image), typeof(Button)); go.transform.SetParent(parent, false); var r = go.GetComponent<RectTransform>(); r.anchorMin = r.anchorMax = anchor; r.sizeDelta = size; r.anchoredPosition = Vector2.zero; go.GetComponent<Image>().color = new Color(0.05f, 0.05f, 0.05f, 0.62f); go.GetComponent<Button>().onClick.AddListener(() => action()); var txt = new GameObject("Text", typeof(Text)); txt.transform.SetParent(go.transform, false); var tr = txt.GetComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = tr.offsetMax = Vector2.zero; var t = txt.GetComponent<Text>(); t.text = label; t.font = Resources.GetBuiltinResource<Font>("Arial.ttf"); t.fontSize = 20; t.alignment = TextAnchor.MiddleCenter; t.color = Color.white; }
}
