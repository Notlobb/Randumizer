using System.Collections.ObjectModel;

namespace FaxanaduRando.Randomizer
{
    public enum Music
    {
        Random,
        None,
        Unchanged,
    }

    public enum Soundtrack
    {
        Original,
        Community,
        Mix,
    }

    public enum BeeProjectileMode
    {
        None,
        One,
        Some,
        OneSpellAllProjectiles,
        SomeSpellsAllProjectiles,
        All,
    }

    public class ExtraOptions
    {
        public static bool RandomizePalettes { get; set; } = false;
        public static bool RandomizeEnemyPalettes { get; set; } = false;
        public static bool RandomizeSounds { get; set; } = false;
        public static bool AppendSuffix { get; set; } = false;
        public static BeeProjectileMode BeeProjectiles { get; set; } = BeeProjectileMode.None;
        public static Music MusicSetting { get; set; } = Music.Unchanged;
        public static Soundtrack SoundtrackSetting { get; set; } = Soundtrack.Original;
    }

    public class MusicSettings : ObservableCollection<string>
    {
        public MusicSettings()
        {
            Add("Random");
            Add("None");
            Add("Unchanged");
        }
    }

    public class SoundtrackSettings : ObservableCollection<string>
    {
        public SoundtrackSettings()
        {
            Add("Original");
            Add("Community");
            Add("Mix");
        }
    }

    public class BeeProjectileSettings : ObservableCollection<string>
    {
        public BeeProjectileSettings()
        {
            Add("No changes");
            Add("One spell and one enemy projectile");
            Add("Some spells and some enemy projectiles");
            Add("One spell and all enemy projectiles");
            Add("Some spells and all enemy projectiles");
            Add("All spells and all enemy projectiles");
        }
    }

    public class MusicConverter : EnumConverter<Music>
    {
    }
}
