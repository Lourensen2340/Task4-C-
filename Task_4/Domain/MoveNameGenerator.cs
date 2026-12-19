using System.Data.SqlTypes;

namespace Task_4.Domain
{
    public static class MoveNameGenerator
    {
        private static readonly string[] DefaultThreeMoves = ["Rock", "Paper", "Scissors"];
        
        public static string GeneralUniqueName { get; set; }

        private static readonly string[] NiceNames =
        [
            "Osiris", "Fire", "Borg", "Frost", "Volt", "Hydra", "Chronos",
        "Nova", "Eclipse", "Titan", "Mirage", "Venom", "Aether", "Golem",
        "Phoenix", "Quasar", "Vortex", "Siren", "Obsidian", "Zephyr"
        ];
    }
}
