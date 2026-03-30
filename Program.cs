using System;
using System.IO;
using System.Text.RegularExpressions;
using ImageMagick;


class Program
{
    static bool overWriteAll = false;
    static void ConvertToJpeg(string inPath,string outPath)
    {
        string outFile = Path.ChangeExtension(inPath, ".jpg");
        Console.WriteLine($"Converting {inPath}");
        using (var image = new MagickImage(inPath))
        {
            image.Quality = 90;
            string newFullPath = Path.Join(outPath, Path.GetFileName(outFile));
            string userAnswer = null;
            if (File.Exists(newFullPath) && !overWriteAll)
            { 
                while (userAnswer == null || !Regex.IsMatch(userAnswer, "^[aAyYnN]$"))
                {
                    Console.WriteLine($"File already exists \n{newFullPath}\nWould you like to OverWrite?\nType (Y) for Yes (N) for No or (A) for All.");
                    userAnswer = Console.ReadLine();
                }
                    if (Regex.IsMatch(userAnswer, "^[aA]$"))
                    {
                        overWriteAll = true;
                    }
                    if (Regex.IsMatch(userAnswer, "^[nN]$"))
                    {
                        Console.WriteLine($"Skipping {inPath}");
                        return;
                    }
            }
            if ( overWriteAll || !File.Exists(newFullPath) || (userAnswer != null && Regex.IsMatch(userAnswer, "^[yY]$")) )
            {
                try
                {
                    image.Write(newFullPath);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Unable to convert to Jpeg\n{inPath}\n{ex.Message}");
                }
            }
          
        }

    }
    static void Main(string[] args)
    {
        //Console.WriteLine("Path to Folder of HEIC photos:");
        string folderPath;
        do
        {
            Console.Write("Path to folder containing HEIC photos:");
            folderPath = Console.ReadLine();
        } while (!Directory.Exists(folderPath));

        var files = Directory.GetFiles(folderPath).Where(f => f.EndsWith(".heic", StringComparison.OrdinalIgnoreCase));
        string jpegDirectory = Path.Join(folderPath, "JPEG");
        if (!Directory.Exists(jpegDirectory))
        {
            Directory.CreateDirectory(jpegDirectory);
        }
        foreach (string file in files)
        {
            ConvertToJpeg(file,jpegDirectory);
        }

    }

    }