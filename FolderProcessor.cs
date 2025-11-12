using System;
using System.IO;



namespace AdobeAutomationWithUI
{
    public class FolderProcessor
    {
        /// <summary>
        /// Processes a parent directory, creating a 'scans' subfolder in each immediate child directory
        /// and moving all other contents (files and subdirectories) into that 'scans' folder.
        /// </summary>
        /// <param name="parentPath">The full path to the parent directory to process.</param>
        public static void OrganizeFolders(string parentPath)
        {
            // --- Input Validation ---
            if (!Directory.Exists(parentPath))
            {
                Console.Error.WriteLine($"Error: The specified parent path '{parentPath}' does not exist. Please ensure the path is correct.");
                return; // Exit the function if the parent path is invalid
            }

            Console.WriteLine($"Starting to process folders in: {parentPath}");
            Console.WriteLine("---");

            try
            {
                // Get all immediate subdirectories within the parent path
                string[] childDirectories = Directory.GetDirectories(parentPath);

                if (childDirectories.Length == 0)
                {
                    Console.WriteLine($"No subdirectories found in '{parentPath}' to process.");
                    return;
                }

                foreach (string currentFolderFullPath in childDirectories)
                {
                    string currentFolderName = Path.GetFileName(currentFolderFullPath);
                    string scansPath = Path.Combine(currentFolderFullPath, "scans");

                    Console.WriteLine($"Processing folder: {currentFolderName}");

                    // --- Create the 'scans' folder if it doesn't exist ---
                    if (!Directory.Exists(scansPath))
                    {
                        try
                        {
                            Directory.CreateDirectory(scansPath);
                            Console.WriteLine($"  Created 'scans' folder in {currentFolderName}");

                            // --- Move all other items into the 'scans' folder ---
                            // Get all files and subdirectories in the current folder, excluding 'scans'
                            string[] itemsToMove = Directory.GetFileSystemEntries(currentFolderFullPath);

                            foreach (string itemToMoveFullPath in itemsToMove)
                            {
                                string itemToMoveName = Path.GetFileName(itemToMoveFullPath);

                                // Skip the 'scans' folder itself
                                if (string.Equals(itemToMoveName, "scans", StringComparison.OrdinalIgnoreCase))
                                {
                                    continue;
                                }

                                string destinationPath = Path.Combine(scansPath, itemToMoveName);

                                try
                                {
                                    // Check if it's a file or a directory and move accordingly
                                    if (File.Exists(itemToMoveFullPath))
                                    {
                                        File.Move(itemToMoveFullPath, destinationPath);
                                        Console.WriteLine($"  Moved file '{itemToMoveName}' to 'scans'");
                                    }
                                    else if (Directory.Exists(itemToMoveFullPath))
                                    {
                                        Directory.Move(itemToMoveFullPath, destinationPath);
                                        Console.WriteLine($"  Moved directory '{itemToMoveName}' to 'scans'");
                                    }
                                    else
                                    {
                                        Console.WriteLine($"  Skipping unknown item type: '{itemToMoveName}'");
                                    }
                                }
                                catch (Exception moveEx)
                                {
                                    Console.Error.WriteLine($"  Failed to move '{itemToMoveName}' in '{currentFolderName}': {moveEx.Message}");
                                }
                            }
                        }
                        catch (Exception createEx)
                        {
                            Console.Error.WriteLine($"  Failed to create 'scans' folder in '{currentFolderName}': {createEx.Message}");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"  'scans' folder already exists in {currentFolderName}. Skipping content move for this folder.");
                        // If 'scans' already exists, the PowerShell script implies it skips moving
                        // existing content into it. This C# version mimics that behavior.
                    }
                    Console.WriteLine("---");
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"An unexpected error occurred during processing: {ex.Message}");
            }

            Console.WriteLine("Script execution completed. ✨");
        }
    }
}