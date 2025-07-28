using api.Models;

namespace api.Mappers;

public class JobFileMapper
{
    public static List<JobApplicationFile> toFileEntity(List<IFormFile> files, List<string> savedPaths, int formId)
    {
        if (files.Count != savedPaths.Count)
            throw new InvalidOperationException("Number of files dont match with the number of paths.");

        var fileEntities = new List<JobApplicationFile>();

        for (int i = 0; i < files.Count; i++)
        {
            fileEntities.Add(new JobApplicationFile()
            {
                OriginalFileName = files[i].FileName,
                FilePath = savedPaths[i],
                JobApplicationFormId = formId
            });
        }

        return fileEntities;
    }
}