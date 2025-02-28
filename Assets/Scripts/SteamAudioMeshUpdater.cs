using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using SteamAudio;

public class SteamAudioMeshUpdater : MonoBehaviour
{
    public ARMeshManager meshManager;
    public SteamAudioSource audioSource;

    void Start()
    {
        if (meshManager == null)
            meshManager = FindObjectOfType<ARMeshManager>();

        if (meshManager != null)
        {
            meshManager.meshesChanged += OnMeshesChanged;
            Debug.Log("✅ SteamAudioMeshUpdater: ARMeshManager detected and ready.");
        }
        else
        {
            Debug.LogError("❌ SteamAudioMeshUpdater: ARMeshManager not found! Ensure it's attached to XR Origin.");
        }

        if (audioSource == null)
        {
            audioSource = FindObjectOfType<SteamAudioSource>();
        }

        if (audioSource == null)
        {
            Debug.LogError("❌ Steam Audio Source NOT FOUND! Ensure `SoundObject` has a `Steam Audio Source` component.");
        }
        else
        {
            Debug.Log("✅ Steam Audio Source found!");
        }
    }

    void OnMeshesChanged(ARMeshesChangedEventArgs args)
    {
        foreach (var meshFilter in args.added)
        {
            AddSteamAudioGeometry(meshFilter);
        }
    }

    void AddSteamAudioGeometry(MeshFilter meshFilter)
    {
        if (!meshFilter.gameObject.GetComponent<SteamAudioGeometry>())
        {
            var geometry = meshFilter.gameObject.AddComponent<SteamAudioGeometry>();
            Debug.Log($"🔊 Steam Audio Geometry Assigned: {meshFilter.gameObject.name}");
            Debug.Log($"📏 Mesh Position: {meshFilter.transform.position}");
        }

        if (audioSource != null)
        {
            Debug.Log($"🎧 Occlusion Enabled: {audioSource.occlusion}");
            Debug.Log($"🔁 Reflections Enabled: {audioSource.reflections}");
            Debug.Log($"🔊 Transmission Type: {audioSource.transmission}");
        }
    }

    void OnApplicationQuit()
    {
        Debug.Log("🔻 Shutting down Steam Audio Manager safely...");
        SteamAudioManager.ShutDown();  // Use static reference
    }

    void OnApplicationPause(bool pause)
    {
        if (pause)
        {
            Debug.Log("🔻 Pausing application: Shutting down Steam Audio Manager...");
            SteamAudioManager.ShutDown();  // Use static reference
        }
    }
}
