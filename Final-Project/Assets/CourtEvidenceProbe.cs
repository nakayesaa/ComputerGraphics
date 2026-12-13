using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Linq;
using Unity.Profiling;
using UnityEngine;

public sealed class CourtEvidenceProbe : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void StartOnRequest()
    {
        string work = Environment.GetEnvironmentVariable("COURT_EVIDENCE_OUTPUT");
        if (string.IsNullOrWhiteSpace(work))
            return;
        var probe = new GameObject("Court Evidence Probe").AddComponent<CourtEvidenceProbe>();
        probe.StartCoroutine(probe.Collect(work));
    }

    IEnumerator Collect(string path)
    {
        Directory.CreateDirectory(path);
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = -1;
        Screen.SetResolution(1280, 720, FullScreenMode.Windowed);
        var camera = Camera.main;
        camera.transform.SetParent(null, true);
        camera.transform.position = new Vector3(0, 30, 76);
        camera.transform.LookAt(new Vector3(0, 33, -51));
        camera.fieldOfView = 58;
        using var batches = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count");
        using var draws = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count");
        using var setPass = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count");
        using var tris = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count");
        using var cpu = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Main Thread");
        for (int i = 0; i < 120; i++)
            yield return null;
        var rows = new string[300];
        var effects = FindObjectsByType<ParticleSystem>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        UnityEngine.Profiling.Profiler.logFile = Path.Combine(path, "UnityProfiler.raw");
        UnityEngine.Profiling.Profiler.enableBinaryLog = true;
        UnityEngine.Profiling.Profiler.enabled = true;
        UnityEngine.Profiling.Profiler.maxUsedMemory = 64 * 1024 * 1024;
        for (int i = 0; i < rows.Length; i++)
        {
            yield return null;
            rows[i] = string.Join(",", i, (Time.unscaledDeltaTime * 1000).ToString("F4", CultureInfo.InvariantCulture),
                batches.LastValue, draws.LastValue, setPass.LastValue, tris.LastValue,
                (cpu.LastValue / 1e6).ToString("F4", CultureInfo.InvariantCulture), effects.Sum(x => x.particleCount));
        }
        UnityEngine.Profiling.Profiler.enabled = false;
        File.WriteAllLines(Path.Combine(path, "frames.csv"), new[] {
            "sample,frame_ms,batches,draw_calls,set_pass_calls,triangles,main_thread_ms,live_particles" }.Concat(rows));
        File.WriteAllLines(Path.Combine(path, "system.txt"), new[] {
            Application.unityVersion, SystemInfo.operatingSystem, SystemInfo.processorType,
            SystemInfo.graphicsDeviceName, SystemInfo.graphicsDeviceType.ToString(),
            $"{Screen.width}x{Screen.height}", "Senja", "300 frames after 120 warmup frames, VSync off"});
        yield return new WaitForEndOfFrame();
        var screenshot = ScreenCapture.CaptureScreenshotAsTexture();
        File.WriteAllBytes(Path.Combine(path, "court.png"), screenshot.EncodeToPNG());
        Destroy(screenshot);
        Debug.Log("Saved runtime performance evidence.");
        Application.Quit(0);
    }
}
