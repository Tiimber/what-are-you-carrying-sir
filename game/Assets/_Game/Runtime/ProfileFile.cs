using System;
using System.IO;
using UnityEngine;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>Where the profiles are kept: a file, and the one before it in case something happened to the last.</summary>
    public sealed class ProfileFile
    {
        private readonly string path;

        private string Before => path + ".before";

        public ProfileFile(string folder) => path = Path.Combine(folder, "profiles.txt");

        public Profiles Load() => Read(path) ?? Read(Before) ?? FromBeforeThereWereProfiles();

        /// <summary>Written beside the old file and then swapped, so that there is always a whole one.</summary>
        public void Save(Profiles profiles)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                string next = path + ".new";
                File.WriteAllText(next, profiles.Save());
                if (File.Exists(path)) File.Replace(next, path, Before);
                else File.Move(next, path);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                Debug.LogWarning("The progress could not be saved: " + e.Message);
            }
        }

        private static Profiles Read(string file)
        {
            try { return File.Exists(file) ? Profiles.Load(File.ReadAllText(file)) : null; }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }
        }

        private static Profiles FromBeforeThereWereProfiles()
        {
            var profiles = new Profiles();
            profiles[0].Career = PlayerPrefs.GetString("career");
            profiles[0].Learn(PlayerPrefs.GetString("Known topics").Split(','));
            return profiles;
        }
    }
}
