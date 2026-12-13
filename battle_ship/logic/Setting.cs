using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;



namespace battle_ship.logic
{
    public class Setting
    {
        public enum Difficulty
        {
            Easy,
            Medium,
            Hard,
        }

        public class SettingsData
        {
            public float Volume { get; set; }
            public string Difficulty { get; set; }
        }

        public static class GameSettings
        {
            public static Difficulty CurrentDifficulty { get; set; } = Difficulty.Easy;
            public static float Volume { get; set; } = 0.5f;

            private static readonly string FilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.xml");

            public static void Save()
            {
                try
                {
                    SettingsData data = new SettingsData
                    {
                        Volume = Volume,
                        Difficulty = CurrentDifficulty.ToString()
                    };

                    XmlSerializer serializer = new XmlSerializer(typeof(SettingsData));
                    using (TextWriter writer = new StreamWriter(FilePath))
                    {
                        serializer.Serialize(writer, data);
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Ошибка сохранения настроек: {ex.Message}");
                }
            }

            public static void Load()
            {
                try
                {
                    if (File.Exists(FilePath))
                    {
                        XmlSerializer serializer = new XmlSerializer(typeof(SettingsData));
                        using (TextReader reader = new StreamReader(FilePath))
                        {
                            SettingsData data = (SettingsData)serializer.Deserialize(reader);

                            Volume = data.Volume;
                            if (Enum.TryParse(data.Difficulty, out Difficulty diff))
                            {
                                CurrentDifficulty = diff;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Ошибка загрузки настроек: {ex.Message}");
                }
            }
        }
    }
}
