using System.Reflection.PortableExecutable;
using System.Security.Cryptography;

namespace SoumaPrinter;

internal static class SdkProbe
{
    // Metadata only. No driver initialization, card movement or laser commands.
    public static int Run(string root)
    {
        try
        {
            var manifest = File.ReadAllLines(Path.Combine(root, "SHA256SUMS"));
            var expected = Environment.Is64BitProcess ? Machine.Amd64 : Machine.I386;
            foreach (var name in new[] { "Souma.dll", "EZCAD.dll", "MarkEzd.dll", "Lmc1.dll", "MSR_API.dll" })
            {
                using var stream = File.OpenRead(Path.Combine(root, name));
                var hash = Convert.ToHexString(SHA256.HashData(stream));
                if (!manifest.Contains($"{hash}  {name}")) return 3;
                stream.Position = 0;
                using var reader = new PEReader(stream);
                var actual = reader.PEHeaders.CoffHeader.Machine;
                var flags = reader.PEHeaders.CorHeader?.Flags;
                var portable = actual == Machine.I386 && flags.HasValue &&
                    (flags.Value & (CorFlags.ILOnly | CorFlags.Requires32Bit)) == CorFlags.ILOnly;
                if (!portable && actual != expected)
                {
                    Console.Error.WriteLine($"{name}: SDK {actual}, service {expected}. Select matching service.");
                    return 5;
                }
                Console.WriteLine($"{name}: {actual} OK");
            }
            return 0;
        }
        catch (Exception ex) when (ex is IOException or BadImageFormatException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine(ex.Message);
            return 6;
        }
    }
}
