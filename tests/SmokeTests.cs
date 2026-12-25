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
            string Run(string target)
            {
                using var captured = new StringWriter();
                using var provided = new StringReader("500" + Environment.NewLine + target + Environment.NewLine);
                Console.SetIn(provided);
                Console.SetOut(captured);
                try { entry.Invoke(null, new object[] { new string[] { source } }); }
                finally { Console.SetIn(input); Console.SetOut(output); }
                return captured.ToString();
            }

            Require(Run(destination).Contains("Image compression complete"), "CLI did not report success");
            Require(File.Exists(destination), "CLI output missing");
            using (var encoded = new Bitmap(destination))
                Require(encoded.RawFormat.Guid == ImageFormat.Jpeg.Guid, "Output not JPEG");
            byte[] jpeg = File.ReadAllBytes(destination);
            Require(jpeg.Length <= 500 * 1024, "Output exceeds target");
            Require(Run(destination).Contains("already exists"), "CLI did not reject existing target");
            Require(File.ReadAllBytes(destination).SequenceEqual(jpeg), "Existing target overwritten");
            Require(Run(source).Contains("different from the source"), "CLI did not reject source as output");
            Require(File.ReadAllBytes(source).SequenceEqual(original), "Source changed");

            // Deterministically create a destination after preliminary output-path validation.
            string competing = Path.Combine(dir, "competing.jpg");
            var validate = program.GetMethod("TryGetOutputPath", BindingFlags.Static | BindingFlags.NonPublic)!;
            var write = program.GetMethod("TryWriteOutput", BindingFlags.Static | BindingFlags.NonPublic)!;
            object[] parameters = { source, competing, "" };
            Require((bool)validate.Invoke(null, parameters)!, "Unexpected initial path rejection");
            byte[] competitor = { 1, 2, 3, 4 };
            File.WriteAllBytes(competing, competitor);
            Require(!(bool)write.Invoke(null, new[] { parameters[2], jpeg })!, "Publication should reject competing file");
            Require(File.ReadAllBytes(competing).SequenceEqual(competitor), "Concurrent target changed");
            Require(Directory.GetFiles(dir, ".image-compression-*.tmp").Length == 0, "Staged file was left behind");
            Console.WriteLine("PASS: CLI JPEG success, source and destination preservation, concurrent destination rejection, stage cleanup");
        }
        finally
        {
            Console.SetIn(input);
            Console.SetOut(output);
            Directory.Delete(dir, true);
        }
    }
}
