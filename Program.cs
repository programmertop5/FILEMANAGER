using System;
using System.IO;

namespace FileManager
{
    class MyException : Exception
    {
        public MyException(string message) : base(message) { }
    }

    class FileManagerException : Exception
    {
        public FileManagerException(string message) : base(message) { }
    }

    internal class Program
    {
        static string currDirectory = "";

        static void InfoMenu()
        {
            try
            {
                DirectoryInfo directory = new DirectoryInfo(currDirectory);

                if (!directory.Exists)
                {
                    Console.WriteLine("Directory does not exist!");
                    return;
                }

                Console.Clear();
                Console.WriteLine("Contents of directory {0}:", currDirectory);

                DirectoryInfo[] directories = directory.GetDirectories();
                FileInfo[] files = directory.GetFiles();

                Console.WriteLine("Number of directories: {0}", directories.Length);
                Console.WriteLine("Number of files: {0}", files.Length);

                Console.WriteLine("\nDirectories:");
                if (directories.Length > 0)
                {
                    for (int i = 0; i < directories.Length; i++)
                    {
                        Console.WriteLine((i + 1) + directories[i].Name);
                    }
                }
                else
                {
                    Console.WriteLine("No directories");
                }

                Console.WriteLine("\nFiles:");
                if (files.Length > 0)
                {
                    foreach (var file in files)
                    {
                        Console.WriteLine(file.Name + " Type: " + file.Extension);

                    }
                }
                else
                {
                    Console.WriteLine("No files");
                }

                Console.WriteLine("\nMenu:");
                Console.WriteLine("1. Create file");
                Console.WriteLine("2. Delete file");
                Console.WriteLine("3. Create folder");
                Console.WriteLine("4. Delete folder");
                Console.WriteLine("5. Go to directory by number");
                Console.WriteLine("6. Exit");
                Console.Write("Your choice: ");
            }
            catch (UnauthorizedAccessException)
            {
                throw new Exception();
            }
            catch (MyException)
            {
                throw new FileManagerException("Access to this directory is denied!");
            }
            catch (Exception ex)
            {
                throw new FileManagerException("Error: " + ex.Message);
            }
        }

        static void CreateFile()
        {
            try
            {
                Console.Write("Enter file name: ");
                string fileName = Console.ReadLine();

                if (fileName == null || fileName == "")
                {
                    Console.WriteLine("File name cannot be empty!");
                }
                else
                {
                    string fullPath = currDirectory + "\\" + fileName;
                    if (File.Exists(fullPath))
                    {
                        Console.WriteLine("File already exists!");
                    }
                    else
                    {
                        Console.WriteLine("Enter something for the file: ");
                        string something = Console.ReadLine();
                        File.WriteAllText(fullPath, something);
                        Console.WriteLine("File created!");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error creating file: {0}", ex.Message);
            }
        }

        static void DeleteFile()
        {
            try
            {
                Console.Write("Enter file name to delete: ");
                string fileName = Console.ReadLine();
                string fullPath = currDirectory + "\\" + fileName;

                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                    Console.WriteLine("File deleted!");
                }
                else
                {
                    Console.WriteLine("File not found!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error deleting file: {0}", ex.Message);
            }
        }

        static void CreateDirectory()
        {
            try
            {
                Console.Write("Enter folder name: ");
                string directoryName = Console.ReadLine();
                string fullPath = currDirectory + "\\" + directoryName;

                if (Directory.Exists(fullPath))
                {
                    Console.WriteLine("Folder already exists!");
                }
                else
                {
                    Directory.CreateDirectory(fullPath);
                    Console.WriteLine("Folder created!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error creating folder: {0}", ex.Message);
            }

        }

        static void DeleteDirectory()
        {
            try
            {
                Console.Write("Enter folder name to delete: ");
                string directoryName = Console.ReadLine();
                string fullPath = currDirectory + "\\" + directoryName;

                if (Directory.Exists(fullPath))
                {
                    Directory.Delete(fullPath, true);
                    Console.WriteLine("Folder deleted!");
                }
                else
                {
                    Console.WriteLine("Folder not found!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error deleting folder: {0}", ex.Message);
            }
        }

        static void GoToDirectoryByNumber()
        {
            try
            {
                DirectoryInfo directory = new DirectoryInfo(currDirectory);
                DirectoryInfo[] directories = directory.GetDirectories();

                if (directories.Length == 0)
                {
                    Console.WriteLine("No available directories!");
                    Console.ReadLine();
                    return;
                }

                Console.Write("Enter directory number: ");
                int number = int.Parse(Console.ReadLine());

                if (number > 0 && number <= directories.Length)
                {
                    currDirectory = directories[number - 1].FullName;
                }
                else
                {
                    Console.WriteLine("Invalid number!");
                    Console.ReadLine();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: {0}", ex.Message);
                Console.ReadLine();
            }
        }

        static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("Enter starting directory: ");
                currDirectory = Console.ReadLine();
                if (Directory.Exists(currDirectory))
                    break;
                Console.WriteLine("Directory does not exist. Try again.");
            }

            bool exit = false;
            while (!exit)
            {
                InfoMenu();
                string choice = Console.ReadLine();


                switch (choice)
                {
                    case "1":
                        CreateFile();
                        break;
                    case "2":
                        DeleteFile();
                        break;
                    case "3":
                        CreateDirectory();
                        break;
                    case "4":
                        DeleteDirectory();
                        break;
                    case "5":
                        GoToDirectoryByNumber();
                        break;
                    case "6":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice, please try again.");
                        Console.ReadLine();
                        break;
                }
            }
        }
    }
}
