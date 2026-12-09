using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public sealed class Phase1PaperStreet : MonoBehaviour
{
    private readonly List<Material> materials = new List<Material>();
    private Mesh boxMesh;
    private Material source;
    private Material kraft;
    private Material fold;
    private Material roof;
    private Material lilac;
    private Material window;
    private Material darkWindow;
    private readonly List<Sprite> sprites = new List<Sprite>();
    private Camera view;
    private CameraClearFlags previousClear;
    private Color previousBackground;

    private void OnEnable()
    {
        view = Camera.main;
        if (view == null) return;
        previousClear = view.clearFlags;
        previousBackground = view.backgroundColor;
        view.clearFlags = CameraClearFlags.SolidColor;
        view.backgroundColor = new Color32(26, 22, 48, 255);
    }

    private void OnDisable()
    {
        if (view == null) return;
        view.clearFlags = previousClear;
        view.backgroundColor = previousBackground;
    }

    private void Start()
    {
        MeshRenderer runway = GetComponent<MeshRenderer>();
        boxMesh = GetComponent<MeshFilter>().sharedMesh;
        source = runway.sharedMaterial;
        Texture2D paper = Resources.Load<Texture2D>("Phase2Paper/PaperTop");
        kraft = MaterialFor(new Color32(207, 157, 112, 255), paper);
        fold = MaterialFor(new Color32(164, 116, 93, 255), paper);
        roof = MaterialFor(new Color32(52, 43, 78, 255));
        lilac = MaterialFor(new Color32(93, 67, 104, 255));
        window = MaterialFor(new Color32(211, 147, 79, 255));
        window.EnableKeyword("_EMISSION");
        window.SetColor("_EmissionColor", new Color(0.22f, 0.095f, 0.035f));
        darkWindow = MaterialFor(new Color32(36, 30, 57, 255));
        runway.sharedMaterial = MaterialFor(new Color32(193, 147, 118, 255), paper);

        var street = new GameObject("Paper town scenery").transform;
        street.SetParent(transform, true);
        for (int i = 0; i < 16; i++)
        {
            for (int side = -1; side <= 1; side += 2)
                AddHouse(street, side, -5f + i * 5.8f + (side == 1 ? 1.3f : 0f), i);
        }

        for (int i = 0; i < 17; i++)
            Block(street, "Pressed runway seam", new Vector3(0, 0.005f, -10f + i * 5f),
                new Vector3(7.95f, 0.008f, 0.027f), fold);

        AddSprite(street, "Paper tree", "Phase2Paper/PaperTree", new Vector3(-5.1f, 0, 1.3f), 5.2f);
        AddSprite(street, "Paper bunting", "Phase2Paper/PaperPennants", new Vector3(-5.3f, 3.65f, 2.1f), 1.05f);
        AddSprite(street, "Folded crane", "Phase2Paper/PaperCrane", new Vector3(4.28f, 0.03f, -1.6f), 0.48f);

        GameObject[] roots = gameObject.scene.GetRootGameObjects();
        foreach (GameObject root in roots)
        {
            if (root.TryGetComponent(out ChoiceGate gate))
                DressGate(gate);
        }

        street.gameObject.AddComponent<Phase1CaseCards>().Build(roots);
    }

    private void DressGate(ChoiceGate gate)
    {
        Transform parent = gate.transform;
        foreach (Light light in parent.GetComponentsInChildren<Light>(true))
        {
            light.intensity *= 1.45f;
            light.range *= 1.18f;
        }
        var frame = new GameObject("Folded paper double gate").transform;
        frame.SetParent(parent, false);
        foreach (string name in new[] { "LeftWall", "CenterDivider", "RightWall", "LeftDoor", "RightDoor" })
        {
            Transform original = parent.Find(name);
            if (original != null && original.TryGetComponent(out Renderer visible))
                visible.enabled = false;
        }

        foreach (string name in new[] { "LeftLabel_Artwork", "RightLabel_Artwork" })
        {
            Transform artwork = parent.Find(name);
            if (artwork != null)
                artwork.gameObject.SetActive(false);
        }
        // Reuse the original English TextMesh labels; the artwork contains baked-in Chinese.
        foreach (string name in new[] { "LeftLabel", "RightLabel" })
        {
            Transform label = parent.Find(name);
            if (label == null) continue;
            label.localPosition = new Vector3(label.localPosition.x, 3.36f, -0.47f);
            if (label.TryGetComponent(out TextMesh text)) text.characterSize = 0.04f;
            label.gameObject.SetActive(true);
        }

        // One shared outer arch surrounds the two open lanes.
        Arch(frame, 0f, 3.98f, 3.52f, 0.85f, 0.5f, kraft);
        Block(frame, "Central paper jamb", new Vector3(0f, 1.42f, 0f),
            new Vector3(0.32f, 2.84f, 0.73f), fold);
        for (int side = -1; side <= 1; side += 2)
        {
            Arch(frame, side * 1.95f, 1.78f, 2.23f, 0.56f, 0.24f, fold);
            Block(frame, "Option card backing", new Vector3(side * 1.95f, 3.36f, -0.32f),
                new Vector3(2.49f, 0.96f, 0.2f), fold);
            Block(frame, "Amber paper lantern", new Vector3(side * 3.88f, 2.28f, -0.52f),
                new Vector3(0.31f, 0.39f, 0.28f), window, 12f);
            Block(frame, "Folded lamp shade", new Vector3(side * 3.88f, 2.51f, -0.52f),
                new Vector3(0.4f, 0.12f, 0.35f), fold, 12f);
        }

        float signX = gate.gateIndex % 2 == 1 ? 4.77f : -4.77f;
        Block(frame, "Case sign paper stand", new Vector3(signX, 0.25f, -4.31f),
            new Vector3(0.15f, 0.50f, 0.16f), fold);

        if (gate.gateIndex != 1) return;
        AddSprite(frame, "Paper CRT display", "Phase1Paper/PaperComputer",
            new Vector3(-4.6f, 0.8f, -2.6f), 1.4f);
        Block(frame, "CRT cardboard stand", new Vector3(-4.6f, 0.4f, -2.55f),
            new Vector3(1.5f, 0.8f, 1.14f), fold);
    }

    private void AddSprite(Transform parent, string name, string path, Vector3 position, float height)
    {
        Texture2D texture = Resources.Load<Texture2D>(path);
        if (texture == null) return;
        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
            new Vector2(0.5f, 0f), texture.height / height);
        sprites.Add(sprite);
        var display = new GameObject(name).AddComponent<SpriteRenderer>();
        display.transform.SetParent(parent, false);
        display.transform.localPosition = position;
        display.sprite = sprite;
    }

    private void Arch(Transform parent, float center, float radius, float shoulder, float rise,
        float width, Material material)
    {
        Vector3[] profile =
        {
            new Vector3(-radius, 0), new Vector3(-radius, shoulder),
            new Vector3(-radius * 0.73f, shoulder + rise * 0.66f),
            new Vector3(0, shoulder + rise),
            new Vector3(radius * 0.73f, shoulder + rise * 0.66f),
            new Vector3(radius, shoulder), new Vector3(radius, 0)
        };
        for (int i = 1; i < profile.Length; i++)
        {
            Vector3 edge = profile[i] - profile[i - 1];
            Vector3 midpoint = (profile[i] + profile[i - 1]) / 2f + Vector3.right * center;
            Block(parent, "Scored arch panel", midpoint, new Vector3(edge.magnitude + width * 0.48f,
                width, 0.66f), material, Mathf.Atan2(edge.y, edge.x) * Mathf.Rad2Deg);
        }
    }

    private void AddHouse(Transform parent, int side, float z, int index)
    {
        float height = 3.5f + (index % 3) * 0.65f;
        float x = side * (7.5f + (index % 2) * 0.45f);
        Block(parent, "Folded house", new Vector3(x, height * 0.5f - 0.15f, z),
            new Vector3(3.4f, height, 4.6f), index % 2 == 0 ? lilac : roof);
        for (int slope = -1; slope <= 1; slope += 2)
        {
            Block(parent, "Pitched paper roof", new Vector3(x + slope * 0.96f, height + 0.42f, z),
                new Vector3(2.24f, 0.19f, 4.95f), roof, -slope * 28f);
        }

        float frontage = x - side * 1.73f;
        for (int row = 0; row < 2; row++)
        {
            float y = height - 0.83f - row * 1.31f;
            Material glass = (row + index + side + 1) % 3 == 0 ? window : darkWindow;
            Block(parent, "Paper window frame", new Vector3(frontage, y, z - 0.58f),
                new Vector3(0.12f, 0.69f, 1.07f), fold);
            for (int pane = -1; pane <= 1; pane += 2)
                Block(parent, "Inset window pane", new Vector3(frontage - side * 0.066f, y, z - 0.58f + pane * 0.24f),
                    new Vector3(0.025f, 0.48f, 0.4f), glass);
        }
    }

    private void Block(Transform parent, string name, Vector3 position, Vector3 size,
        Material material, float angle = 0f)
    {
        var block = new GameObject(name);
        block.transform.SetParent(parent, false);
        block.transform.localPosition = position;
        block.transform.localScale = size;
        block.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
        block.AddComponent<MeshFilter>().sharedMesh = boxMesh;
        block.AddComponent<MeshRenderer>().sharedMaterial = material;
    }

    private Material MaterialFor(Color color, Texture2D texture = null)
    {
        var material = new Material(source);
        material.SetColor("_BaseColor", color);
        if (texture != null) material.SetTexture("_BaseMap", texture);
        material.SetFloat("_Smoothness", 0.07f);
        materials.Add(material);
        return material;
    }

    private void OnDestroy()
    {
        foreach (Material material in materials)
            Destroy(material);
        foreach (Sprite sprite in sprites)
            Destroy(sprite);
    }
}
