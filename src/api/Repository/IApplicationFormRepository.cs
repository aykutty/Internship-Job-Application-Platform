using api.Models;

namespace api.Repository;

public interface IApplicationFormRepository
{
    Task GetFileByIdAsync(int fileId);
    public Task AddAsync<T>(T form) where T : ApplicationForm;
}