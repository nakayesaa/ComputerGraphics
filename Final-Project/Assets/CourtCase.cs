using UnityEngine;

[RequireComponent(typeof(player), typeof(SwordDisplay), typeof(ThroneSeat))]
public sealed class CourtCase : MonoBehaviour
{
    [SerializeField] private Camera view;
    [SerializeField] private Transform guard;
    [SerializeField] private Transform witness;
    [SerializeField] private Transform dock;
    [SerializeField] private Transform feastSword;
    [SerializeField] private Transform passage;
    [SerializeField] private Transform hearingView;
    [SerializeField] private Transform transferOrder;
    [SerializeField] private ParticleSystem verdictBurst;
    [SerializeField] private AudioSource gavel;

    private enum Stage { Briefing, Investigation, Hearing, Verdict, Closed }
    private enum Interaction { None, Guard, Witness, Dock, Order }
    private enum Verdict { Delayed = 1, Cleared = 2, Inquiry = 3 }

    private Stage stage;
    private player movement;
    private Rigidbody body;
    private ThroneSeat seat;
    private SwordDisplay sword;
    private bool hasTestimony;
    private bool hasOrder;
    private bool verifiedOrder;
    private bool epilogueSeen;
    private Verdict verdict;
    private Vector3 walkingViewPosition;
    private Quaternion walkingViewRotation;
    private Vector3 walkingPosition;
    private Vector3 walkingVelocity;
    private string speaker;
    private string line;
    private float subtitleUntil;
    private GUIStyle headingStyle;
    private GUIStyle textStyle;
    private GUIStyle markerStyle;

    private bool InHearing => stage == Stage.Hearing || stage == Stage.Verdict;
    public bool ClaimsInteract => InHearing || NearestInteraction() != Interaction.None;

    private void Awake()
    {
        movement = GetComponent<player>();
        body = GetComponent<Rigidbody>();
        seat = GetComponent<ThroneSeat>();
        sword = GetComponent<SwordDisplay>();
    }

    private void Update()
    {
        if (InHearing && Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            return;
        }

        if (Cursor.lockState != CursorLockMode.Locked)
        {
            if (InHearing && Input.GetMouseButtonDown(0))
                Cursor.lockState = CursorLockMode.Locked;
            return;
        }

        if (seat.IsSeated)
            return;

        if (stage == Stage.Hearing)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1))
                ChooseVerdict(Verdict.Delayed);
            else if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2))
                ChooseVerdict(Verdict.Cleared);
            else if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3))
                ChooseVerdict(Verdict.Inquiry);
            else if (Input.GetKeyDown(KeyCode.Tab))
                Adjourn();
            return;
        }

        if (stage == Stage.Verdict)
        {
            if (Input.GetKeyDown(KeyCode.R))
                RestartCase();
            else if (verdict == Verdict.Delayed && Input.GetKeyDown(KeyCode.Tab))
                Adjourn();
            else if (Input.GetKeyDown(KeyCode.E))
                CloseHearing();
            return;
        }

        if (Input.GetKeyDown(KeyCode.E))
            Interact();
    }

    private Interaction NearestInteraction()
    {
        Vector3 eye = view.transform.position;
        if (stage == Stage.Briefing)
            return Near(eye, guard, 19f) ? Interaction.Guard : Interaction.None;
        if (stage == Stage.Closed)
        {
            if (Near(eye, guard, 19f))
                return Interaction.Guard;
            return Near(eye, witness, 17f) ? Interaction.Witness : Interaction.None;
        }
        if (stage != Stage.Investigation)
            return Interaction.None;
        if (Near(eye, dock, 15f))
            return Interaction.Dock;
        if (hasOrder && !verifiedOrder && Near(eye, guard, 19f))
            return Interaction.Guard;
        if (Near(eye, witness, 17f))
            return Interaction.Witness;
        if (!hasOrder && transferOrder != null && Near(eye, transferOrder, 15f))
            return Interaction.Order;
        return Interaction.None;
    }

    private static bool Near(Vector3 eye, Transform target, float range)
    {
        return (eye - target.position).sqrMagnitude <= range * range;
    }

    private void Interact()
    {
        switch (NearestInteraction())
        {
            case Interaction.Guard:
                if (stage == Stage.Investigation)
                {
                    verifiedOrder = true;
                    Speak("Penjaga", "Ini segel kepala penjaga dan tanda tangan juru tulis. Aku bisa mengesahkan surat ini untuk sidang.");
                    break;
                }
                if (stage == Stage.Closed)
                    RestartCase();
                stage = Stage.Investigation;
                Speak("Penjaga", "Kau dituduh mengambil pedang upacara. Cari pedangnya di Feast Hall, lewat gerbang di belakangmu.");
                break;
            case Interaction.Witness:
                if (stage == Stage.Closed)
                {
                    epilogueSeen = true;
                    Speak("Mira, tamu jamuan", verdict switch
                    {
                        Verdict.Inquiry => "Hakim mengutus panitera mengambil buku jaga. Surat itu akhirnya akan diperiksa secara resmi.",
                        Verdict.Cleared => "Aku dengar kau dibebaskan. Kalau panitera datang, aku siap mengulang kesaksianku.",
                        _ => "Aku masih bisa bersaksi. Surat perintahnya ada di meja tulis di ujung lorong jamuan."
                    });
                    break;
                }
                hasTestimony = true;
                Speak("Mira, tamu jamuan", "Kepala penjaga membawa pedang ke sini. Surat perintahnya ada di meja tulis di ujung lorong jamuan.");
                break;
            case Interaction.Order:
                hasOrder = true;
                transferOrder.gameObject.SetActive(false);
                Speak("Surat mutasi", "Pedang upacara dipindahkan ke Feast Hall sebelum jamuan. Bawa surat ini ke penjaga untuk mengesahkan segelnya.");
                break;
            case Interaction.Dock:
                if (sword.IsHeld)
                    OpenHearing();
                else
                    Speak("Panitera", "Bawa pedang kerajaan ke dok agar sidang bisa dimulai.");
                break;
        }
    }

    private void OpenHearing()
    {
        sword.SubmitEvidence();
        stage = Stage.Hearing;
        walkingViewPosition = view.transform.localPosition;
        walkingViewRotation = view.transform.localRotation;
        walkingPosition = body.position;
        walkingVelocity = body.linearVelocity;
        movement.enabled = false;
        body.linearVelocity = Vector3.zero;
        body.isKinematic = true;
        view.transform.SetPositionAndRotation(hearingView.position, hearingView.rotation);
    }

    private void ChooseVerdict(Verdict response)
    {
        if (response == Verdict.Cleared && !hasTestimony ||
            response == Verdict.Inquiry && (!hasTestimony || !verifiedOrder))
            return;

        verdict = response;
        stage = Stage.Verdict;
        verdictBurst.Clear();
        verdictBurst.Play();
        gavel.Play();
    }

    private void Adjourn()
    {
        CloseHearing();
        sword.ReclaimEvidence();
        stage = Stage.Investigation;
    }

    private void CloseHearing()
    {
        view.transform.localPosition = walkingViewPosition;
        view.transform.localRotation = walkingViewRotation;
        body.position = walkingPosition;
        body.isKinematic = false;
        body.linearVelocity = walkingVelocity;
        movement.enabled = true;
        stage = Stage.Closed;
        subtitleUntil = 0f;
    }

    private void RestartCase()
    {
        if (InHearing)
            CloseHearing();

        sword.ResetEvidence();
        hasTestimony = false;
        hasOrder = false;
        verifiedOrder = false;
        epilogueSeen = false;
        if (transferOrder != null)
            transferOrder.gameObject.SetActive(true);
        stage = Stage.Briefing;
    }

    private void Speak(string name, string dialogue)
    {
        speaker = name;
        line = dialogue;
        subtitleUntil = Time.unscaledTime + 9f;
    }

    private void OnGUI()
    {
        if (headingStyle == null)
        {
            headingStyle = new GUIStyle(GUI.skin.label) { fontSize = 16, fontStyle = FontStyle.Bold };
            headingStyle.normal.textColor = new Color(1f, 0.83f, 0.53f);
            textStyle = new GUIStyle(GUI.skin.label) { fontSize = 14, wordWrap = true };
            markerStyle = new GUIStyle(GUI.skin.box) { fontSize = 14, alignment = TextAnchor.MiddleCenter };
        }

        if (InHearing)
        {
            DrawHearing();
            return;
        }

        string objective = stage switch
        {
            Stage.Briefing => "Bicara dengan penjaga di samping dok.",
            Stage.Investigation when !sword.IsHeld => "Ambil pedang kerajaan di Feast Hall.",
            Stage.Investigation => "Bawa pedang ke dok di Trial Hall.",
            _ when verdict == Verdict.Delayed => "Sidang ditunda. Bicara dengan penjaga untuk ulang.",
            _ when epilogueSeen => "Kasus selesai. Penjaga bisa memulai kasus baru.",
            _ => "Putusan selesai. Temui Mira untuk penutup."
        };
        float width = Screen.width < 710 ? Screen.width - 32 : 310f;
        float top = Screen.width < 710 ? 100f : 16f;
        Panel(new Rect(Screen.width - width - 16f, top, width, stage == Stage.Investigation ? 106f : 83f));
        GUI.Label(new Rect(Screen.width - width - 4f, top + 5f, width - 24f, 24f), "Sidang Pedang Kerajaan", headingStyle);
        GUI.Label(new Rect(Screen.width - width - 4f, top + 30f, width - 24f, 45f), objective, textStyle);
        if (stage == Stage.Investigation)
        {
            string note = hasTestimony ? "Kesaksian Mira tercatat" : "Opsional: tanya Mira di meja jamuan";
            GUI.Label(new Rect(Screen.width - width - 4f, top + 57f, width - 24f, 24f), note, textStyle);
            string orderNote = verifiedOrder ? "Surat mutasi disahkan" : hasOrder ? "Bawa surat ke penjaga" : "Cari surat mutasi di Feast Hall";
            GUI.Label(new Rect(Screen.width - width - 4f, top + 79f, width - 24f, 24f), orderNote, textStyle);
        }

        if (seat.IsSeated)
            return;

        var interaction = NearestInteraction();
        if (interaction != Interaction.None)
        {
            string prompt = interaction switch
            {
                Interaction.Guard when stage == Stage.Closed => "E   Mulai ulang sidang",
                Interaction.Guard => hasOrder ? "E   Sahkan surat mutasi" : "E   Bicara dengan penjaga",
                Interaction.Witness => "E   Bicara dengan Mira",
                Interaction.Order => "E   Ambil surat mutasi",
                _ => sword.IsHeld ? "E   Serahkan pedang dan mulai sidang" : "E   Periksa dok terdakwa"
            };
            GUI.Box(new Rect((Screen.width - 320f) * 0.5f, Screen.height - 68f, 320f, 32f), prompt);
        }

        DrawObjectiveMarker();
        if (Time.unscaledTime < subtitleUntil)
        {
            width = Mathf.Min(580f, Screen.width - 32f);
            var subtitle = new Rect((Screen.width - width) / 2f, Screen.height - 212f, width, 82f);
            Panel(subtitle);
            GUI.Label(new Rect(subtitle.x + 14f, subtitle.y + 7f, width - 28f, 24f), speaker, headingStyle);
            GUI.Label(new Rect(subtitle.x + 14f, subtitle.y + 33f, width - 28f, 45f), line, textStyle);
        }
    }

    private void DrawObjectiveMarker()
    {
        if (stage == Stage.Closed)
        {
            if (verdict != Verdict.Delayed && !epilogueSeen)
                Marker(view.transform.position.z > passage.position.z ? witness.position : passage.position + Vector3.forward * 15f,
                    "Temui Mira", 17f);
            return;
        }
        if (stage == Stage.Briefing)
        {
            Marker(guard.position, "Penjaga", 19f);
            return;
        }

        bool inFeast = view.transform.position.z > passage.position.z;
        bool needsFeast = !sword.IsHeld;
        if (inFeast != needsFeast)
        {
            Marker(passage.position + Vector3.forward * (inFeast ? -15f : 15f),
                inFeast ? "Ke Trial Hall" : "Ke Feast Hall", 0f);
        }
        else if (sword.IsHeld)
            Marker(dock.position, "Dok terdakwa", 15f);
        else
            Marker(feastSword.position + Vector3.up * 11f, "Pedang kerajaan", 11f);

        if (inFeast)
        {
            if (!hasTestimony)
                Marker(witness.position, "Mira", 17f);
            else if (!hasOrder && transferOrder != null)
                Marker(transferOrder.position, "Surat mutasi", 15f);
        }
        else if (hasOrder && !verifiedOrder)
            Marker(guard.position, "Sahkan surat", 19f);
    }

    private void Marker(Vector3 worldPosition, string title, float closeRange)
    {
        if ((view.transform.position - worldPosition).sqrMagnitude <= closeRange * closeRange)
            return;

        const float width = 128f;
        Vector3 point = view.WorldToScreenPoint(worldPosition);
        float x = point.x - width * 0.5f;
        float y = Screen.height - point.y - 35f;
        if (point.z < 0)
            x = point.x > Screen.width * .5f ? 12f : Screen.width - width - 12f;
        if (point.z < 0 || x < 12f || x > Screen.width - width - 12f)
        {
            bool left = x < Screen.width * .5f;
            x = left ? 12f : Screen.width - width - 12f;
            y = Screen.height * .47f;
            title = left ? "<  " + title : title + "  >";
        }
        GUI.Box(new Rect(x, Mathf.Clamp(y, 106f, Screen.height - 230f), width, 27f), title, markerStyle);
    }

    private void DrawHearing()
    {
        float width = Mathf.Min(600f, Screen.width - 32f);
        float x = (Screen.width - width) * .5f;
        float y = Screen.height - 213f;
        Panel(new Rect(x, y, width, 195f));
        if (stage == Stage.Hearing)
        {
            GUI.Label(new Rect(x + 16f, y + 9f, width - 32f, 24f), "Hakim", headingStyle);
            GUI.Label(new Rect(x + 16f, y + 36f, width - 32f, 42f), "Pedang itu ditemukan di ruang jamuan. Apa yang bisa kau sampaikan untuk membela diri?", textStyle);
            GUI.Label(new Rect(x + 16f, y + 82f, width - 32f, 20f), "1   Tunjukkan pedang.", textStyle);
            GUI.Label(new Rect(x + 16f, y + 108f, width - 32f, 24f),
                hasTestimony ? "2   Tunjukkan pedang dan sampaikan kesaksian Mira." : "2   Kesaksian Mira belum diperoleh.", textStyle);
            GUI.Label(new Rect(x + 16f, y + 133f, width - 32f, 24f),
                hasTestimony && verifiedOrder ? "3   Ajukan kesaksian Mira dan surat yang disahkan." : "3   Perlu kesaksian Mira dan surat yang disahkan.", textStyle);
            GUI.Label(new Rect(x + 16f, y + 161f, width - 32f, 24f), "Tab   Tunda dan cari bukti lagi", textStyle);
            return;
        }

        GUI.Label(new Rect(x + 16f, y + 9f, width - 32f, 24f), verdict switch
        {
            Verdict.Inquiry => "BEBAS, PENYELIDIKAN DIBUKA",
            Verdict.Cleared => "PUTUSAN BEBAS",
            _ => "SIDANG DITUNDA"
        }, headingStyle);
        GUI.Label(new Rect(x + 16f, y + 38f, width - 32f, 60f), verdict switch
        {
            Verdict.Inquiry => "Hakim: Kesaksian dan surat ini membebaskanmu. Panitera, periksa buku jaga dan panggil kepala penjaga.",
            Verdict.Cleared => "Hakim: Kesaksian Mira menegaskan pedang dipindahkan atas perintah kepala penjaga. Kau bebas.",
            _ => "Hakim: Pedangnya sudah kembali. Pengadilan masih perlu mendengar siapa yang memindahkannya."
        }, textStyle);
        GUI.Label(new Rect(x + 16f, y + 110f, width - 32f, 28f), "E   Kembali eksplorasi     R   Ulangi sidang", textStyle);
        if (verdict == Verdict.Delayed)
            GUI.Label(new Rect(x + 16f, y + 144f, width - 32f, 28f), "Tab   Cari bukti lagi dengan pedang di tangan", textStyle);
    }

    private static void Panel(Rect rect)
    {
        Color previous = GUI.color;
        GUI.color = new Color(.07f, .06f, .045f, .94f);
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = previous;
    }
}
