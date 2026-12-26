using System;
using System.IO;
using System.Reflection;
using System.Linq;
using System.Security.Cryptography;

namespace SoumaPrinter.DeviceHost;

// Diagnostics only: never load native code or invoke an SDK entry point.
internal static class Program
{
    static int Main(string[] args)
    {
        var arch = Environment.Is64BitProcess ? "x64" : "x86";
        Console.WriteLine("HOST " + arch);
        if (args.Length == 1 && args[0] == "--self-test") return 0;
        if (args.Length != 2 || args[0] != "--probe") return 2;
        try
        {
            var root = Path.GetFullPath(args[1]);
            var manifest = File.ReadAllLines(Path.Combine(root, "SHA256SUMS"));
            foreach (var name in new[] { "Souma.dll", "EZCAD.dll", "MarkEzd.dll", "Lmc1.dll", "MSR_API.dll" })
            {
                var file = Path.Combine(root, name);
                var bytes = File.ReadAllBytes(file);
                using (var hash = SHA256.Create())
                {
                    var digest = BitConverter.ToString(hash.ComputeHash(bytes)).Replace("-", "");
                    if (!manifest.Contains(digest + "  " + name)) return 3;
                }
                var header = BitConverter.ToInt32(bytes, 60);
                if (BitConverter.ToInt32(bytes, header) != 0x4550) return 4;
                var machine = BitConverter.ToUInt16(bytes, header + 4);
                if (machine != (Environment.Is64BitProcess ? 0x8664 : 0x14c))
                {
                    Console.Error.WriteLine("Architecture mismatch: " + name);
                    return 5;
                }
                if (name == "Souma.dll" || name == "EZCAD.dll" || name == "MSR_API.dll")
                    Console.WriteLine(AssemblyName.GetAssemblyName(file).FullName);
                else Console.WriteLine(name + " PE OK");
            }
            return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine(ex.GetType().Name); return 6; }
    }
}
