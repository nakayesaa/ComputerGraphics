using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public sealed class ThroneRoomLighting : MonoBehaviour
{
    [SerializeField] private Light keyLight;
    [SerializeField] private Material nightSkybox;
    [SerializeField] private ParticleSystem nightBurst;

    private Material duskSkybox;
    private float duskIntensity;
    private Color duskColor;
    private bool duskUsesColorTemperature;
    private Volume nightVolume;
    private VolumeProfile nightProfile;
    private bool isNight;

    private void Awake()
    {
        duskSkybox = RenderSettings.skybox;
        duskIntensity = keyLight.intensity;
        duskColor = keyLight.color;
        duskUsesColorTemperature = keyLight.useColorTemperature;

        nightProfile = ScriptableObject.CreateInstance<VolumeProfile>();
        ColorAdjustments grade = nightProfile.Add<ColorAdjustments>();
        grade.postExposure.Override(-0.55f);
        grade.colorFilter.Override(new Color(0.82f, 0.9f, 1f));

        var volume = new GameObject("Night Color Grade");
        volume.transform.SetParent(transform, false);
        nightVolume = volume.AddComponent<Volume>();
        nightVolume.isGlobal = true;
        nightVolume.priority = 10f;
        nightVolume.weight = 0f;
        nightVolume.sharedProfile = nightProfile;
    }

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.L))
            return;

        SetNightMode(!isNight);
    }

    private void SetNightMode(bool night)
    {
        isNight = night;
        RenderSettings.skybox = isNight ? nightSkybox : duskSkybox;
        keyLight.intensity = isNight ? duskIntensity * 0.3f : duskIntensity;
        keyLight.color = isNight ? new Color(0.55f, 0.7f, 1f) : duskColor;
        keyLight.useColorTemperature = !isNight && duskUsesColorTemperature;
        nightVolume.weight = isNight ? 1f : 0f;
        if (isNight && nightBurst != null)
            nightBurst.Play();
    }

    private void OnGUI()
    {
        GUI.Box(new Rect(16f, 16f, 330f, 78f), isNight ? "Suasana: Malam" : "Suasana: Senja");
        GUI.Label(new Rect(28f, 45f, 310f, 20f), "WASD + mouse   Space: Lompat   L: Suasana");
        GUI.Label(new Rect(28f, 64f, 310f, 20f), "E: Interaksi   F: Pedang   Esc: Lepas kursor");
    }

    private void OnDestroy()
    {
        Destroy(nightProfile);
    }
}
