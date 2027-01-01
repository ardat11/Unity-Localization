# 🌍 ardat11 Localization System for Unity 6

[![Tests](https://github.com/ardat11/Unity-Localization/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/ardat11/Unity-Localization/actions/workflows/ci.yml)

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![Unity 6+](https://img.shields.io/badge/Unity-6000.x-blue.svg)](https://unity.com/)

A lightweight, asynchronous, and memory-optimized localization system for Unity 6 (6000.x) that syncs directly with Google Sheets.

---

## Install with Unity Package Manager

In Unity 6, open **Window > Package Manager**, choose **Install package from git URL** and enter

```text
https://github.com/ardat11/Unity-Localization.git#v1.0.1
```

Use one installation per project. Back up custom assets before removing older copies from Assets. If your code uses an assembly definition, reference `Ardat11.Localization`.

## 🚀 Unity 6 Features

* **Multi-Sheet Support:** Seamlessly merge multiple Google Sheets tabs into one local database.
* **Async Synchronization:** Non-blocking download process using Editor update callbacks.
* **Memory Efficient:** High-performance `Dictionary<string, string[]>` architecture for low RAM overhead.
* **CSV Parsing:** Supports cells containing commas, escaped quotes and line breaks without breaking the CSV structure.

---

## 🛠️ Setup Instructions

### 1. Google Sheets Preparation
1. Organize your sheet with headers: `Key`, `Turkish`, `English`, etc.

   <img width="512" height="399" alt="image" src="https://github.com/user-attachments/assets/bf05ac8f-e8bf-4b1c-b8cd-409e1d230e85" />

2. Navigate to **File > Share > Publish to web**.

   <img width="512" height="400" alt="image" src="https://github.com/user-attachments/assets/a6fb453c-a752-4b02-a5d3-86f85637ebde" />


3. Select the desired tab and choose **Comma-separated values (.csv)**. Copy the link (that I've cencored). Repeat this process to obtain a link for each tab. 

   <img width="350" height="520" alt="image" src="https://github.com/user-attachments/assets/2d569ff9-0cb5-4886-a732-1602f3da187d" />


### 2. Unity configuration

1. Import TMP Essential Resources if prompted. Create `Assets/Resources` if needed.
2. In that folder choose **Create > Localization > Settings**. Keep the name `LocalizationSettings.asset`. If you imported the Settings Menu sample, use its existing asset instead.
3. Enter the published CSV URLs, language codes and default language. Keep a single settings asset and a single translation file in Resources across the project. Sync writes beside the settings asset, outside the package cache.

   This is the configured version of the LocalizationSettings for the sample spreadsheet.

     <img width="234" height="415" alt="image" src="https://github.com/user-attachments/assets/6bf9b54e-d48c-4988-888e-6a2ec5710aaa" />


### 3. Syncing Data

1. Go to **Tools > Localization > Open Sync Window**.
2. Select LocalizationSettings and click **Download & Merge All Sheets**.
3. Sync again after editing a sheet. Successful syncs refresh the cache and active labels.

    <img width="238" height="454" alt="image" src="https://github.com/user-attachments/assets/c6028d2b-d1be-4c58-8067-fae9d3bddd0a" />

---

## 📖 Usage

### UI Setup
1. Use the LocalizedText or LocalizedButton prefab in the package’s `Assets/Prefabs` folder **or** Add the `LocalizedText` component to a desired object and assign Tmp value.
2. Set key value. In the example instance if I set it "key1" the english version written would be "Hello"
3. The text area will be overwritten and translated into selected language every time the game starts, the language is changed, or the 'Reset Static Manager & Cache' button is pressed.

    <img width="230" height="581" alt="image" src="https://github.com/user-attachments/assets/9b6a345c-356f-4858-a1d0-5765fb43bb77" />

### Code Examples
```csharp
using ardat11_Localization;

// Sets the language globally. This automatically updates all UI elements associated with a LocalizedText script.
LocalizationManager.CurrentLanguage = "tr";

// Retrieves a translation manually. Use this for dynamic content, such as item listings or hover tooltips.
string val = LocalizationManager.Localize("start_game_key");
```

## Sheet rules

- Start with Key followed by one column per language. Prefer code headers such as Key,en,tr. The order may vary between tabs.
- For legacy display names such as English and Turkish, put the first tab in the configured language order. Use the same names on later tabs.
- Keep keys unique across tabs. Failed downloads, empty sheets, invalid headers and malformed CSV leave the previous file intact.
- Missing or blank translations use the default language. If that also fails, the result is MISSING_ followed by the key.

## Tests

With Unity Test Framework installed, add `com.ardat11.localization` to the top-level `testables` array in `Packages/manifest.json`. Run `Ardat11.Localization.Tests` in the Edit Mode tab of Test Runner.

## Continuous integration and releases

Every branch push and pull request runs the Unity-independent NUnit tests on .NET 8 and checks the UPM archive. Run the Unity Test Runner separately for engine and scene behaviour.

Use stable Semantic Versioning. Increment PATCH for compatible fixes, MINOR for compatible features and MAJOR for breaking changes. Commit the new version in `package.json`, then push the matching tag (for example, `v1.2.3`). Only a passing tag build publishes a GitHub Release with generated notes and an installable `.tgz` file. To pin a Git installation, append the published tag as `#v1.2.3` to the package URL.
