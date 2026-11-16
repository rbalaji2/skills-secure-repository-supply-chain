using System;
using System.IO;
using System.IO.Compression;
using Xunit;
using Xunit.Extensions;
using Attendees;

namespace AttendeeTest
{
    public class AttendeeTest
    {
        [Fact]
        public void AttendeeExistsReturnTrue()
        {
            Attendee attendee = new Attendee();
            bool doesExist = attendee.AddAttendee("doesnotexist");
            Assert.False(doesExist, "The attendee does not exist");
        }

        [Fact]
        public void WriteToDirectory_DoesNotExtractEntryOutsideDestinationDirectory()
        {
            string tempRoot = System.IO.Path.Combine(System.IO.Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            string destination = System.IO.Path.Combine(tempRoot, "destination");
            string archivePath = System.IO.Path.Combine(tempRoot, "traversal.zip");
            string escapedPath = System.IO.Path.Combine(tempRoot, "escaped.txt");
            Directory.CreateDirectory(destination);

            try
            {
                using (var file = File.Create(archivePath))
                using (var archive = new ZipArchive(file, ZipArchiveMode.Create))
                using (var writer = new StreamWriter(archive.CreateEntry("../escaped.txt").Open()))
                {
                    writer.Write("test");
                }

                using (var file = File.OpenRead(archivePath))
                using (var archive = new ZipArchive(file, ZipArchiveMode.Read))
                {
                    ZipArchiveEntry entry = archive.GetEntry("../escaped.txt");
                    Assert.NotNull(entry);
                    Assert.Throws<InvalidDataException>(() => new Attendee().WriteToDirectory(entry, destination));
                }

                Assert.False(File.Exists(escapedPath), "The archive entry must not escape the destination directory.");
            }
            finally
            {
                if (Directory.Exists(tempRoot))
                {
                    Directory.Delete(tempRoot, recursive: true);
                }
            }
        }
    }
}
