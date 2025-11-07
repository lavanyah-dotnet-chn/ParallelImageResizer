using System;
using System.IO;
using System.Drawing;
using System.Threading.Tasks;
using System.Linq;

namespace ParallelImageResizer
{
    class Program
    {
        static void Main(string[] args)
        {
            string inputFolder = @"C:\Users\Lavanyah.B\Desktop\lav\Images";
            string outputFolder = @"C:\Users\Lavanyah.B\Desktop\lav\Thumnails";

            Console.WriteLine("Thumbnail generation started...");

            Directory.CreateDirectory(outputFolder);

            string[] imageFiles = Directory.GetFiles(inputFolder, "*.*")
                                           .Where(f => f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase)
                                                    || f.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase)
                                                    || f.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                                           .ToArray();

            Parallel.ForEach(imageFiles, (filePath) =>
            {
                try
                {
                    using (System.Drawing.Image original = System.Drawing.Image.FromFile(filePath))
                    {
                        int thumbWidth = 150;
                        int thumbHeight = 150;

                        using (Bitmap thumbnail = new Bitmap(thumbWidth, thumbHeight))
                        {
                            using (Graphics g = Graphics.FromImage(thumbnail))
                            {
                                g.DrawImage(original, 0, 0, thumbWidth, thumbHeight);
                            }

                            string fileName = Path.GetFileName(filePath);
                            string outputPath = Path.Combine(outputFolder, fileName);
                            thumbnail.Save(outputPath);
                            Console.WriteLine($"Processed: {fileName}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing {filePath}: {ex.Message}");
                }
            });

            Console.WriteLine("All thumbnails generated successfully!");
        }
    }
}