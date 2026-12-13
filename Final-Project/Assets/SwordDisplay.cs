using UnityEngine;
using UnityEngine.Rendering;

public sealed class SwordDisplay : MonoBehaviour
{
    [SerializeField] private Transform throne;
    [SerializeField] private Transform view;
    [SerializeField] private Transform feastDisplay;
    [SerializeField] private Transform evidenceDisplay;

    private Transform stand;
    private Transform sword;
    private bool isNear;
    private bool isSubmitted;

    public bool IsHeld { get; private set; }

    private void Start()
    {
        var finishes = throne.GetComponent<MeshRenderer>().sharedMaterials;
        stand = new GameObject("Sword Display Stand").transform;
        stand.SetParent(feastDisplay != null ? feastDisplay : throne, false);
        if (feastDisplay == null)
            stand.localPosition = new Vector3(1.22f, 0f, 0.48f);

        var plinth = GameObject.CreatePrimitive(PrimitiveType.Cube);
        plinth.name = "Iron Sword Plinth";
        Destroy(plinth.GetComponent<Collider>());
        plinth.transform.SetParent(stand, false);
        plinth.transform.localPosition = Vector3.up * 0.27f;
        plinth.transform.localScale = new Vector3(0.53f, 0.54f, 0.45f);
        plinth.GetComponent<Renderer>().sharedMaterial = finishes[0];

        sword = Instantiate(Resources.Load<GameObject>("DisplaySword")).transform;
        sword.name = "Display Sword";
        foreach (var part in sword.GetComponentsInChildren<MeshRenderer>())
        {
            string label = part.gameObject.name;
            int finish = label == "Grip" ? 3
                : label.StartsWith("Guard") || label == "Pommel" ? 2 : 1;
            part.sharedMaterial = finishes[finish];
        }

        DisplayOnStand();
    }

    private void Update()
    {
        isNear = !isSubmitted && (view.position - stand.TransformPoint(0f, 1.4f, 0f)).sqrMagnitude <= 16f * 16f;
        if (!isNear || Cursor.lockState != CursorLockMode.Locked || !Input.GetKeyDown(KeyCode.F))
            return;

        if (IsHeld)
        {
            DisplayOnStand();
        }
        else
            Take();
    }

    private void Take()
    {
        sword.SetParent(view, false);
        sword.localPosition = new Vector3(0.45f, -0.57f, 1.55f);
        sword.localRotation = Quaternion.Euler(-10f, -12f, -22f);
        sword.localScale = Vector3.one * 0.68f;
        SetCastShadows(false);
        IsHeld = true;
    }

    private void DisplayOnStand()
    {
        PlaceSword(stand);
        isSubmitted = false;
    }

    public void SubmitEvidence()
    {
        PlaceSword(evidenceDisplay);
        isSubmitted = true;
        isNear = false;
    }

    public void ResetEvidence()
    {
        DisplayOnStand();
    }

    public void ReclaimEvidence()
    {
        isSubmitted = false;
        Take();
    }

    private void PlaceSword(Transform support)
    {
        sword.SetParent(support, false);
        sword.localPosition = Vector3.up * 0.49f;
        sword.localRotation = Quaternion.Euler(0f, 0f, -12f);
        sword.localScale = Vector3.one * 0.77f;
        SetCastShadows(true);
        IsHeld = false;
    }

    private void SetCastShadows(bool enabled)
    {
        foreach (var part in sword.GetComponentsInChildren<MeshRenderer>())
            part.shadowCastingMode = enabled ? ShadowCastingMode.On : ShadowCastingMode.Off;
    }

    private void OnGUI()
    {
        if (isNear)
        {
            GUI.Box(new Rect((Screen.width - 250f) * 0.5f, Screen.height - 112f, 250f, 32f),
                IsHeld ? "F  Kembalikan pedang" : "F  Ambil pedang kerajaan");
        }
    }
}
