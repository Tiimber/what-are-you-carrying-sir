using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Wayc.Game;
using Wayc.Rules;

namespace Wayc.EditorTools
{
    /// <summary>
    /// Tells the voice studio (Tools/Voice) what is said in the game, and imports the clips it makes. The script is
    /// written again whenever the code has changed, so the studio always knows the current lines.
    /// </summary>
    internal sealed class VoiceScript : AssetPostprocessor
    {
        private const string ScriptPath = "Tools/Voice/script.json", ClipFolder = "Assets/_Game/Resources/Voices/";

        [Serializable] private struct Line { public string id, tone, text; }
        [Serializable] private struct Shift { public string id; public float pitch, headSize; }
        [Serializable] private struct Script { public Shift[] voices; public Line[] lines; }

        [InitializeOnLoadMethod]
        private static void WriteWhenLoaded() => EditorApplication.delayCall += Write;

        [MenuItem("Wayc/Write Voice Script")]
        private static void Write()
        {
            string[] airports = AssetDatabase.FindAssets("t:" + nameof(AirportDefinition))
                .Select(guid => AssetDatabase.LoadAssetAtPath<AirportDefinition>(AssetDatabase.GUIDToAssetPath(guid)).DisplayName).OrderBy(n => n).ToArray();
            // Without airports the project is still importing, and the script would lose its announcements.
            if (airports.Length == 0) return;
            string json = JsonUtility.ToJson(new Script
            {
                voices = Voice.All.Select(v => new Shift { id = v.Id, pitch = v.Pitch, headSize = v.HeadSize }).ToArray(),
                lines = Lines.Spoken(airports).Select(l => new Line { id = l.Id, tone = l.Tone.ToString().ToLowerInvariant(), text = l.Text }).ToArray()
            }, true) + "\n";
            if (!File.Exists(ScriptPath) || File.ReadAllText(ScriptPath) != json) File.WriteAllText(ScriptPath, json);
        }

        private void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith(ClipFolder)) return;
            var importer = (AudioImporter)assetImporter;
            importer.forceToMono = true;
            AudioImporterSampleSettings settings = importer.defaultSampleSettings;
            settings.loadType = AudioClipLoadType.CompressedInMemory;
            settings.compressionFormat = AudioCompressionFormat.Vorbis;
            settings.quality = .6f;
            importer.defaultSampleSettings = settings;
        }
    }
}
