using api.Models;

namespace api.Repository;

public interface IApplicationFormRepository
{
    
    public Task AddAsync<T>(T form) where T : ApplicationForm;
    public Task<T> GetFileByIdAsync<T>(int fileId) where T : class;
}