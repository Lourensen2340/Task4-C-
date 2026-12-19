using System.Security.Cryptography;

namespace Task_4.Domain
{
    public static string GenerateUniqueName(IEnumerable<string> existingMoves)
    {
        var used = new HashSet<string>(
            existingMoves.Where(m => !string.IsNullOrWhiteSpace(m)),
            StringComparer.OrdinalIgnoreCase);

        var shuffled = NiceNames.OrderBy(_ => RandomNumberGenerator.GetInt32(int.MaxValue));
        foreach (var candidate in shuffled)
        {
            if (!used.Contains(candidate))
                return candidate;
        }

        var suffix = 2;
        while (true)
        {
            var baseName = NiceNames[RandomNumberGenerator.GetInt32(NiceNames.Length)];
            var candidate = $"{baseName} {suffix}";
            if (!used.Contains(candidate))
                return candidate;
            suffix++;
        }
    }
}
