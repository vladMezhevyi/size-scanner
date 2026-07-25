public class Program
{
  public static void Main()
  {
    string filePath = GetFilePath();
    Console.WriteLine($"You entered - \"{filePath}\"");

    long size = GetFileSize(filePath);
    Console.WriteLine($"File size is: {size}");
  }

  private static string GetFilePath()
  {
    Console.Clear();
    Console.WriteLine("Enter file path:");

    string? filePath = Console.ReadLine();

    if (filePath == null || filePath == "")
    {
      Console.Clear();
      Console.WriteLine("You must enter a valid file path. Press any key to try again");
      Console.ReadLine();
      return GetFilePath();
    }

    bool exists = FileOrDirectoryExists(filePath);
    if (!exists)
    {
      Console.Clear();
      Console.WriteLine("You must enter a valid file path. Press any key to try again");
      Console.ReadLine();
      return GetFilePath();
    }

    return filePath;
  }

  private static long GetFileSize(string filePath)
  {
    try
    {
      return new FileInfo(filePath).Length;
    }
    catch (System.Exception)
    {
      Console.WriteLine("Unable to calculate file size");
      throw;
    }
  }

  private static bool FileOrDirectoryExists(string path)
  {
    return (Directory.Exists(path) || File.Exists(path));
  }
}