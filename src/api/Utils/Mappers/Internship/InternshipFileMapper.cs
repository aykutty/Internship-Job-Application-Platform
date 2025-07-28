using api.Models;

namespace api.Utils.Mappers.Internship;

public class InternshipFileMapper
{
    public static List<InternshipApplicationFile> ToFileEntity(List<IFormFile> files, List<string> savedPaths)
    {
        if (files.Count != savedPaths.Count)
            throw new InvalidOperationException("Number of files dont match with the number of paths.");

        var fileEntities = new List<InternshipApplicationFile>();

        for (int i = 0; i < files.Count; i++)
        {
            fileEntities.Add(new InternshipApplicationFile
            {
                OriginalFileName = files[i].FileName,
                FilePath = savedPaths[i]
            });
        }

        return fileEntities;
    }
}