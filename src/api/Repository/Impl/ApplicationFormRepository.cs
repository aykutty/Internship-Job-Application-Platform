using api.Data;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repository.Impl;

public class ApplicationFormRepository : IApplicationFormRepository
{
    private readonly ApplicationDBContext _context;

    public ApplicationFormRepository(ApplicationDBContext context)
    {
        _context = context;
    }
    
    public async Task AddAsync<T>(T form) where T : ApplicationForm
    {
        _context.Set<T>().Add(form);
        await _context.SaveChangesAsync();
    }

    public Task GetFileByIdAsync(int fileId)
    {
        throw new NotImplementedException();
    }
}