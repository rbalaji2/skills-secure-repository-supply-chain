using System;
using System.IO;
using System.IO.Compression;

namespace Attendees
{

    public class Attendee
    {
        public void WriteToDirectory(ZipArchiveEntry entry, string destDirectory)
        {
            string destinationRoot = Path.GetFullPath(destDirectory);
            string destinationPrefix = destinationRoot.EndsWith(Path.DirectorySeparatorChar.ToString())
                ? destinationRoot
                : destinationRoot + Path.DirectorySeparatorChar;
            string destFileName = Path.GetFullPath(Path.Combine(destinationRoot, entry.FullName));
            StringComparison pathComparison = OperatingSystem.IsWindows()
                ? StringComparison.OrdinalIgnoreCase
                : StringComparison.Ordinal;

            if (!destFileName.StartsWith(destinationPrefix, pathComparison))
            {
                throw new InvalidDataException("The archive entry would be extracted outside the destination directory.");
            }

            entry.ExtractToFile(destFileName);
        }
        
        public bool AddAttendee(string added)
        {
            if (added == "exists") {
                  return true;
            }
            return false;
        }      
    }
}