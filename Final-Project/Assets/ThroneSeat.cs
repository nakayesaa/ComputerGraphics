using UnityEngine;

public sealed class ThroneSeat : MonoBehaviour
{
    [SerializeField] private Transform[] thrones;
    [SerializeField] private Transform view;

    private player movement;
    private Rigidbody body;
    private CourtCase courtCase;
    private Transform nearbyThrone;
    private Vector3 standingViewPosition;
    private Quaternion standingViewRotation;
    private bool isSeated;

    public bool IsSeated => isSeated;

    private void Awake()
    {
        movement = GetComponent<player>();
        body = GetComponent<Rigidbody>();
        courtCase = GetComponent<CourtCase>();
    }

    private void Update()
    {
        if (isSeated)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
                Cursor.lockState = CursorLockMode.None;

            if (Input.GetKeyDown(KeyCode.E))
                Stand();

            return;
        }

        nearbyThrone = null;
        if (courtCase != null && courtCase.ClaimsInteract)
            return;

        float nearestDistance = 24f * 24f;
        foreach (Transform throne in thrones)
        {
            float distance = (view.position - throne.TransformPoint(0f, 1.25f, 0.25f)).sqrMagnitude;
            if (distance <= nearestDistance)
            {
                nearbyThrone = throne;
                nearestDistance = distance;
            }
        }

        if (nearbyThrone != null && Cursor.lockState == CursorLockMode.Locked && Input.GetKeyDown(KeyCode.E))
            Sit(nearbyThrone);
    }

    private void Sit(Transform throne)
    {
        standingViewPosition = view.localPosition;
        standingViewRotation = view.localRotation;
        movement.enabled = false;
        body.linearVelocity = Vector3.zero;
        body.isKinematic = true;

        Vector3 eyePosition = throne.TransformPoint(0f, 1.25f, 0.25f);
        view.SetPositionAndRotation(eyePosition, Quaternion.LookRotation(throne.forward));
        isSeated = true;
    }

    private void Stand()
    {
        view.localPosition = standingViewPosition;
        view.localRotation = standingViewRotation;
        body.isKinematic = false;
        movement.enabled = true;
        Cursor.lockState = CursorLockMode.Locked;
        isSeated = false;
    }

    private void OnGUI()
    {
        if (!isSeated && nearbyThrone == null)
            return;

        GUI.Box(new Rect((Screen.width - 240f) * 0.5f, Screen.height - 70f, 240f, 32f),
            isSeated ? "E  Berdiri" : "E  Duduk di Iron Throne");
    }
}
