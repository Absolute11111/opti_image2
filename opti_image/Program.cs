using System;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.PixelFormats;

class Program
{
    static void Main(string[] args)
    {
        string sourceDir = args.Length > 0 ? args[0] : "images";
        string outRoot = args.Length > 1 ? args[1] : "output";

        // Ensure source folder exists and contains some images. If not, create sample images.
        if (!Directory.Exists(sourceDir))
        {
            Directory.CreateDirectory(sourceDir);
            Console.WriteLine($"Source folder not found. Created '{sourceDir}' and sample images.");
            CreateSampleImages(sourceDir, 5);
        }

        var allowed = new[] { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".webp" };
        var files = Directory.EnumerateFiles(sourceDir)
                             .Where(f => allowed.Contains(Path.GetExtension(f), StringComparer.OrdinalIgnoreCase))
                             .ToList();

        if (files.Count == 0)
        {
            Console.WriteLine("No images found in the source folder. Creating sample images.");
            CreateSampleImages(sourceDir, 5);
            files = Directory.EnumerateFiles(sourceDir)
                             .Where(f => allowed.Contains(Path.GetExtension(f), StringComparer.OrdinalIgnoreCase))
                             .ToList();
        }

        // Resolutions to generate (height in pixels)
        var sizes = new Dictionary<string,int>
        {
            ["1080p"] = 1080,
            ["720p"] = 720,
            ["480p"] = 480
        };

        // Prepare output folders
        var seqDir = Path.Combine(outRoot, "sequential");
        var parDir = Path.Combine(outRoot, "parallel");
        Directory.CreateDirectory(seqDir);
        Directory.CreateDirectory(parDir);

        // Run sequential version
        var sw = Stopwatch.StartNew();
        ProcessSequential(files, sizes, seqDir);
        sw.Stop();
        var timeSeq = sw.ElapsedMilliseconds;
        Console.WriteLine($"Sequential finished in {timeSeq} ms");

        // Run parallel version
        sw.Restart();
        ProcessParallel(files, sizes, parDir);
        sw.Stop();
        var timePar = sw.ElapsedMilliseconds;
        Console.WriteLine($"Parallel finished in {timePar} ms");

        // Write summary
        var summary = new List<string>
        {
            "# Résultats d'optimisation",
            "",
            $"Date: {DateTime.Now:O}",
            $"Images sources: {files.Count}",
            $"Résolutions: {string.Join(", ", sizes.Keys)}",
            $"Total généré par run: {files.Count * sizes.Count}",
            "",
            $"Sequential: {timeSeq} ms",
            $"Parallel: {timePar} ms",
            "",
            "Dossiers:",
            $"- {seqDir}",
            $"- {parDir}",
            ""
        };

        File.WriteAllLines(Path.Combine(outRoot, "README.md"), summary);
        Console.WriteLine("Summary written to output/README.md");
    }

    // Simple synchronous sequential processing
    static void ProcessSequential(List<string> files, Dictionary<string,int> sizes, string outDir)
    {
        foreach (var file in files)
        {
            try
            {
                Console.WriteLine("Processing (S): " + Path.GetFileName(file));
                using var image = Image.Load(file);
                var name = Path.GetFileNameWithoutExtension(file);
                var ext = Path.GetExtension(file);

                foreach (var kv in sizes)
                {
                    var label = kv.Key;
                    var targetHeight = kv.Value;
                    var targetWidth = (int)Math.Round(image.Width * (targetHeight / (double)image.Height));
                    using var result = image.Clone(ctx => ctx.Resize(new ResizeOptions { Size = new SixLabors.ImageSharp.Size(targetWidth, targetHeight), Mode = ResizeMode.Max }));
                    var outPath = Path.Combine(outDir, $"{name}_{label}{ext}");
                    result.Save(outPath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error processing " + file + " : " + ex.Message);
            }
        }
    }

    // Simple parallel processing using Parallel.ForEach
    static void ProcessParallel(List<string> files, Dictionary<string,int> sizes, string outDir)
    {
        var po = new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount) };
        Parallel.ForEach(files, po, file =>
        {
            try
            {
                Console.WriteLine("Processing (P): " + Path.GetFileName(file));
                using var image = Image.Load(file);
                var name = Path.GetFileNameWithoutExtension(file);
                var ext = Path.GetExtension(file);

                foreach (var kv in sizes)
                {
                    var label = kv.Key;
                    var targetHeight = kv.Value;
                    var targetWidth = (int)Math.Round(image.Width * (targetHeight / (double)image.Height));
                    using var result = image.Clone(ctx => ctx.Resize(new ResizeOptions { Size = new SixLabors.ImageSharp.Size(targetWidth, targetHeight), Mode = ResizeMode.Max }));
                    var outPath = Path.Combine(outDir, $"{name}_{label}{ext}");
                    result.Save(outPath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error processing " + file + " : " + ex.Message);
            }
        });
    }

    // Create simple colored sample images so students can run the project immediately
    static void CreateSampleImages(string folder, int count)
    {
        var colors = new[] {
            SixLabors.ImageSharp.Color.FromRgb(220, 20, 60),
            SixLabors.ImageSharp.Color.FromRgb(34, 139, 34),
            SixLabors.ImageSharp.Color.FromRgb(30, 144, 255),
            SixLabors.ImageSharp.Color.FromRgb(255, 215, 0),
            SixLabors.ImageSharp.Color.FromRgb(255, 105, 180)
        };

        for (int i = 0; i < count; i++)
        {
            using var img = new Image<Rgba32>(1920, 1080);
            img.Mutate(x => x.BackgroundColor(colors[i % colors.Length]));
            var path = Path.Combine(folder, $"sample_{i + 1}.jpg");
            img.Save(path);
        }
    }
}
