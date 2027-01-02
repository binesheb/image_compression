using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Reflection;

internal static class SmokeTests
{
    static void Require(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }

    // A deterministic interrupted copy, not a real filesystem outage.
    private sealed class InterruptedCopyStream : MemoryStream
    {
        public override void CopyTo(Stream destination, int bufferSize)
        {
            destination.WriteByte(0xAB);
            throw new IOException("Synthetic interrupted output copy.");
        }
    }

    static void Main()
    {
        string dir = Path.Combine(Path.GetTempPath(), "image-compression-test-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        TextReader input = Console.In;
        TextWriter output = Console.Out;
        try
        {
            string source = Path.Combine(dir, "input.png");
            string destination = Path.Combine(dir, "output.jpg");
            using (var bitmap = new Bitmap(32, 32))
            {
                bitmap.SetPixel(0, 0, Color.Blue);
                bitmap.Save(source, ImageFormat.Png);
            }
            byte[] original = File.ReadAllBytes(source);
            var program = Assembly.Load("ImageCompression").GetType("ImageCompression.Program", true)!;
            var entry = program.Assembly.EntryPoint!;
            (int ExitCode, string Message) Run(string target, string size = "500", string? inputPath = null)
            {
                using var captured = new StringWriter();
                using var provided = new StringReader(size + Environment.NewLine + target + Environment.NewLine);
                Console.SetIn(provided);
                Console.SetOut(captured);
                int exitCode;
                try { exitCode = (int)entry.Invoke(null, new object[] { new string[] { inputPath ?? source } })!; }
                finally { Console.SetIn(input); Console.SetOut(output); }
                return (exitCode, captured.ToString());
            }

            var success = Run(destination);
            Require(success.ExitCode == 0 && success.Message.Contains("Image compression complete"), "CLI did not report success");
            Require(File.Exists(destination), "CLI output missing");
            using (var encoded = new Bitmap(destination))
                Require(encoded.RawFormat.Guid == ImageFormat.Jpeg.Guid, "Output not JPEG");
            byte[] jpeg = File.ReadAllBytes(destination);
            Require(jpeg.Length <= 500 * 1024, "Output exceeds target");
            Require(success.Message.Contains($"{jpeg.Length} bytes"), "Output size does not match file");
            var existing = Run(destination);
            Require(existing.ExitCode == 2 && existing.Message.Contains("already exists"), "CLI did not reject existing target");
            Require(File.ReadAllBytes(destination).SequenceEqual(jpeg), "Existing target overwritten");
            var same = Run(source);
            Require(same.ExitCode == 2 && same.Message.Contains("different from the source"), "CLI did not reject source as output");
            Require(File.ReadAllBytes(source).SequenceEqual(original), "Source changed");

            string invalidTarget = Path.Combine(dir, "invalid.jpg");
            Require(Run(invalidTarget, size: "0").ExitCode == 2, "Invalid size did not fail");
            Require(Run(invalidTarget, inputPath: Path.Combine(dir, "missing.png")).ExitCode == 2, "Missing input did not fail");
            string corrupt = Path.Combine(dir, "corrupt.png");
            File.WriteAllText(corrupt, "not an image");
            Require(Run(invalidTarget, inputPath: corrupt).ExitCode == 4, "Corrupt input did not fail");
            Require(!File.Exists(invalidTarget), "Invalid input created output");
            // Reject invalid destinations before engaging the decoder, even for corrupt source bytes.
            var directoryTarget = Run(dir, inputPath: corrupt);
            Require(directoryTarget.ExitCode == 2 && directoryTarget.Message.Contains("existing directory"), "Directory target was not rejected before decoding");
            var missingParent = Run(Path.Combine(dir, "missing", "output.jpg"), inputPath: corrupt);
            Require(missingParent.ExitCode == 2 && missingParent.Message.Contains("directory does not exist"), "Missing parent was not rejected before decoding");
            Require(Directory.GetFiles(dir, ".image-compression-*.tmp").Length == 0, "Invalid destination staged output");

            // A large synthetic image cannot fit into 1 KiB at any JPEG quality.
            string noise = Path.Combine(dir, "noise.png");
            using (var bitmap = new Bitmap(256, 256))
            {
                var random = new Random(123);
                for (int y = 0; y < bitmap.Height; y++)
                    for (int x = 0; x < bitmap.Width; x++)
                        bitmap.SetPixel(x, y, Color.FromArgb(random.Next(256), random.Next(256), random.Next(256)));
                bitmap.Save(noise, ImageFormat.Png);
            }
            string bestEffort = Path.Combine(dir, "best-effort.jpg");
            var oversize = Run(bestEffort, size: "1", inputPath: noise);
            Require(oversize.ExitCode == 3 && File.Exists(bestEffort), "Oversize result must preserve best effort and signal exit 3");
            Require(new FileInfo(bestEffort).Length > 1024, "Best effort fixture unexpectedly fits target");
            Require(oversize.Message.Contains($"{new FileInfo(bestEffort).Length} bytes"), "Best effort size report is incorrect");

            // Deterministically create a destination after preliminary output-path validation.
            string competing = Path.Combine(dir, "competing.jpg");
            var validate = program.GetMethod("TryGetOutputPath", BindingFlags.Static | BindingFlags.NonPublic)!;
            var write = program.GetMethod("TryWriteOutput", BindingFlags.Static | BindingFlags.NonPublic)!;
            object[] parameters = { source, competing, "" };
            Require((bool)validate.Invoke(null, parameters)!, "Unexpected initial path rejection");
            byte[] competitor = { 1, 2, 3, 4 };
            File.WriteAllBytes(competing, competitor);
            using (var jpegStream = new MemoryStream(jpeg, writable: false))
                Require(!(bool)write.Invoke(null, new object[] { parameters[2], jpegStream })!, "Publication should reject competing file");
            Require(File.ReadAllBytes(competing).SequenceEqual(competitor), "Concurrent target changed");
            Require(Directory.GetFiles(dir, ".image-compression-*.tmp").Length == 0, "Staged file was left behind");
            string interrupted = Path.Combine(dir, "interrupted.jpg");
            using (var interruptedCopy = new InterruptedCopyStream())
                Require(!(bool)write.Invoke(null, new object[] { interrupted, interruptedCopy })!, "Interrupted copy should fail");
            Require(!File.Exists(interrupted), "Partial copy published output");
            Require(Directory.GetFiles(dir, ".image-compression-*.tmp").Length == 0, "Interrupted copy left temporary output");
            Require(File.ReadAllBytes(source).SequenceEqual(original), "Interrupted copy changed source");
            Console.WriteLine("PASS: CLI JPEG success, source and destination preservation, concurrent destination rejection, interrupted copy cleanup, explicit exit codes and byte counts");
        }
        finally
        {
            Console.SetIn(input);
            Console.SetOut(output);
            Directory.Delete(dir, true);
        }
    }
}
