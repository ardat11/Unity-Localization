using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;

namespace ardat11_Localization
{
    public class LocalizationEditor : EditorWindow
    {
        private LocalizationSettings settings;
        private readonly List<string> sheets = new List<string>();
        private string[] urls;
        private UnityWebRequest request;

        [MenuItem("Tools/Localization/Open Sync Window")]
        public static void ShowWindow() => GetWindow<LocalizationEditor>("Localizer Sync");

        private void OnGUI()
        {
            if (urls != null) EditorGUILayout.HelpBox($"Downloading sheet {sheets.Count + 1} of {urls.Length}", MessageType.Info);
            using (new EditorGUI.DisabledScope(urls != null))
            {
                settings = (LocalizationSettings)EditorGUILayout.ObjectField("Settings Asset", settings, typeof(LocalizationSettings), false);
                if (settings == null)
                {
                    EditorGUILayout.HelpBox("Select a LocalizationSettings asset.", MessageType.Info);
                    return;
                }

                if (GUILayout.Button("Download & Merge All Sheets")) StartDownload();
                if (GUILayout.Button("Reset Static Manager & Cache")) ResetManager();
            }
        }

        private void StartDownload()
        {
            urls = settings.googleSheetsUrls?.ToArray();
            if (urls == null || urls.Length == 0)
            {
                urls = null;
                Debug.LogError("Configure at least one CSV URL.");
                return;
            }
            EditorApplication.update += UpdateDownload;
            UpdateDownload();
        }

        private void UpdateDownload()
        {
            try
            {
                if (request == null)
                {
                    int index = sheets.Count;
                    if (!Uri.TryCreate(urls[index], UriKind.Absolute, out var url)
                        || (url.Scheme != "https" && url.Scheme != "http"))
                        throw new FormatException("Invalid CSV URL.");

                    Repaint();
                    request = UnityWebRequest.Get(url);
                    request.timeout = 30;
                    request.SendWebRequest();
                }

                if (!request.isDone) return;
                if (request.result != UnityWebRequest.Result.Success)
                    throw new IOException($"Download failed (HTTP {request.responseCode}).");

                sheets.Add(request.downloadHandler.text);
                request.Dispose();
                request = null;
                if (sheets.Count < urls.Length) return;

                string path = AssetDatabase.GetAssetPath(settings);
                if (!path.StartsWith("Assets/", StringComparison.Ordinal))
                    throw new InvalidOperationException("Use a writable settings asset under Assets/Resources.");
                string directory = Path.GetDirectoryName(path);
                if (Path.GetFileName(directory) != "Resources")
                    throw new InvalidOperationException("Place LocalizationSettings.asset directly under Resources.");
                SheetSync.Save(directory, settings.saveFileName, settings.languageCodes,
                    settings.defaultLanguage, sheets, urls.Length);
                AssetDatabase.Refresh();
                ResetManager();
                Debug.Log($"Localization synced {sheets.Count} sheets.");
                Cleanup();
            }
            catch (Exception e)
            {
                string source = sheets.Count < urls.Length ? $" sheet {sheets.Count + 1}" : "";
                Cleanup();
                Debug.LogError($"Localization sync failed{source}. {e.Message}");
            }
        }

        private void OnDisable() => Cleanup();

        private void Cleanup()
        {
            EditorApplication.update -= UpdateDownload;
            if (request != null)
            {
                if (!request.isDone) request.Abort();
                request.Dispose();
                request = null;
            }
            sheets.Clear();
            urls = null;
            Repaint();
        }

        private void ResetManager()
        {
            LocalizationManager.Initialize(settings);
#if UNITY_6000_5_OR_NEWER
            foreach (var text in FindObjectsByType<LocalizedText>())
#else
            foreach (var text in FindObjectsByType<LocalizedText>(FindObjectsSortMode.None))
#endif
                text.Refresh();
        }
    }
}
