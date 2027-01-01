using System;
using System.Collections.Generic;
using UnityEngine;

namespace ardat11_Localization
{
    public static class LocalizationManager
    {
        private static TranslationTable table;
        private static List<string> languages = new List<string>();
        private static string currentLanguage = "";
        private static bool initialized;

        public static event Action OnLanguageChanged;

        public static string CurrentLanguage
        {
            get
            {
                EnsureInitialized();
                return currentLanguage;
            }
            set
            {
                EnsureInitialized();
                string next = table?.ResolveLanguage(value) ?? value?.Trim() ?? "";
                if (currentLanguage == next) return;
                currentLanguage = next;
                OnLanguageChanged?.Invoke();
            }
        }

        public static string Localize(string key)
        {
            EnsureInitialized();
            return table?.Localize(key, currentLanguage) ?? $"MISSING_{key}";
        }

        public static List<string> GetAvailableLanguages()
        {
            EnsureInitialized();
            return new List<string>(languages);
        }

        private static void EnsureInitialized()
        {
            if (!initialized) Initialize(Resources.Load<LocalizationSettings>("LocalizationSettings"));
        }

        public static void Initialize(LocalizationSettings settings)
        {
            initialized = true;
            if (settings == null)
            {
                Debug.LogError("LocalizationSettings.asset is missing from Resources.");
                return;
            }

            var asset = Resources.Load<TextAsset>(settings.saveFileName);
            if (asset == null)
            {
                Debug.LogError($"Missing Resources/{settings.saveFileName}.txt. Sync localization sheets first.");
                return;
            }
            try
            {
                var next = new TranslationTable(settings.languageCodes, settings.defaultLanguage, new[] { asset.text });
                table = next;
                languages = settings.languageCodes.ConvertAll(code => code.Trim());
                currentLanguage = next.ResolveLanguage(currentLanguage);
            }
            catch (FormatException e)
            {
                Debug.LogError($"Localization data rejected. {e.Message}");
            }
        }
    }
}
