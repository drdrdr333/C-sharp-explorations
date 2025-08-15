using System.IO;

namespace FileUtils
{
    public class FileUtilities
    {
        /// <summary>
        /// Writes text to a file, in current directory
        /// </summary>
        /// <param name="filename">name of file to create</typeparam>
        /// <param name="textToWrite">text to write into file</param>
        public static void WriteTextToFile(string filename, string textToWrite) {
            try
            {
                string currentDirectory = Directory.GetCurrentDirectory();
                string locationForFile = Path.Combine(currentDirectory, filename);
                using StreamWriter writer = new StreamWriter(locationForFile);
                writer.Write(textToWrite);
                writer.Dispose();
                writer.Close();
                if (File.Exists(locationForFile))
                {
                    Console.WriteLine($"File {filename} successfully created...");
                }
                else {
                    Console.WriteLine("File not written...");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Something went wrong..{ex.Message}");
            }
        }

        /// <summary>
        /// Determines if the file was actually created
        /// </summary>
        /// <param name="locale">location to look in</typeparam>
        internal bool FileExists(string locale) {
            if (Directory.Exists(locale)) {
                return true;
            }
            return false;
        }

    }
}
