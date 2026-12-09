using System.Text.Json;

namespace Phantom
{
    internal sealed class SettingsStore
    {
        private static readonly string PathToFile = Path.Combine(AppContext.BaseDirectory, "Saves", "HydraSettings.json");

        public void Save(Settings snapshot)
        {
            string? folder = Path.GetDirectoryName(PathToFile);
            Directory.CreateDirectory(folder!);
            File.WriteAllText(PathToFile, JsonSerializer.Serialize(snapshot));
        }

        public Settings Load()
        {
            if (!File.Exists(PathToFile))
                return EmptySnapshot();

            try
            {
                string file = File.ReadAllText(PathToFile);

                return JsonSerializer.Deserialize<Settings>(file) ?? EmptySnapshot();
            }
            catch (JsonException)
            {
                return EmptySnapshot();
            }
        }

        private static Settings EmptySnapshot() => new Settings(new List<HttpLoginerConfig>(), new List<DictionaryAttackConfig>(), new List<BruteForceConfig>(), new List<CrackResult>());
    }
}
