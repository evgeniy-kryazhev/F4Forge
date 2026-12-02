using System.Buffers.Binary;
using System.Globalization;
using System.Text;

namespace F4Forge.Generator.Parser;

public static class CoffArchiveSymbols
{
    public static HashSet<string> Read(IEnumerable<string> archivePaths)
    {
        var symbols = new HashSet<string>(StringComparer.Ordinal);
        foreach (var path in archivePaths)
        {
            ReadArchive(path, symbols);
        }

        return symbols;
    }

    private static void ReadArchive(string path, HashSet<string> symbols)
    {
        using var stream = File.OpenRead(path);
        Span<byte> signature = stackalloc byte[8];
        Span<byte> header = stackalloc byte[60];
        stream.ReadExactly(signature);
        stream.ReadExactly(header);
        if (!signature.SequenceEqual("!<arch>\n"u8) ||
            Encoding.ASCII.GetString(header[..16]).TrimEnd() != "/" ||
            !header[58..].SequenceEqual("`\n"u8) ||
            !int.TryParse(Encoding.ASCII.GetString(header[48..58]).Trim(), NumberStyles.None,
                CultureInfo.InvariantCulture, out var size) ||
            size < sizeof(uint) || size > stream.Length - stream.Position)
        {
            throw new InvalidDataException($"Invalid COFF archive symbol index in '{path}'.");
        }

        // The first linker member stores big-endian offsets followed by the names.
        var data = new byte[size];
        stream.ReadExactly(data);
        var count = BinaryPrimitives.ReadUInt32BigEndian(data);
        if (count > (data.Length - sizeof(uint)) / (sizeof(uint) + 1))
        {
            throw new InvalidDataException($"Invalid COFF archive symbol count in '{path}'.");
        }

        var names = data.AsSpan(sizeof(uint) + (int)count * sizeof(uint));
        for (var index = 0; index < count; index++)
        {
            var terminator = names.IndexOf((byte)0);
            if (terminator <= 0)
            {
                throw new InvalidDataException($"Invalid COFF archive symbol name in '{path}'.");
            }

            symbols.Add(Encoding.UTF8.GetString(names[..terminator]));
            names = names[(terminator + 1)..];
        }
    }
}
