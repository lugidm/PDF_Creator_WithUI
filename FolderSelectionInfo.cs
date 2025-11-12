using System;

namespace AdobeAutomationWithUI
{
    public struct FolderSelectionInfo
    {
        public bool Accepted { get; set; }
        public string Path { get; set; }
        public string Language { get; set; }

        public FolderSelectionInfo(bool accepted, string path, string language)
        {
            Accepted = accepted;
            Path = path;
            Language = language;
        }
    }
    public static class FolderSelectionHelper
    {
        // Setzt die Sprache für einen bestimmten Pfad
        public static void SetLanguage(List<FolderSelectionInfo> list, string path, string language)
        {
            var item = list.FirstOrDefault(x => x.Path == path);
            if (item.Path != null)
            {
                int idx = list.IndexOf(item);
                list[idx] = new FolderSelectionInfo(item.Accepted, item.Path, language);
            }
        }

        // Setzt Accepted für einen bestimmten Pfad
        public static void SetAccepted(List<FolderSelectionInfo> list, string path, bool accepted)
        {
            var item = list.FirstOrDefault(x => x.Path == path);
            if (item.Path != null)
            {
                int idx = list.IndexOf(item);
                list[idx] = new FolderSelectionInfo(accepted, item.Path, item.Language);
            }
        }
    }
}