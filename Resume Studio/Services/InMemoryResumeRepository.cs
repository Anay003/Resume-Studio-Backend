using Resume_Studio.DTOs;
using Resume_Studio.Interfaces;

namespace Resume_Studio.Services;

public class InMemoryResumeRepository : IResumeRepository
{
    private ResumeDataDTO? _cache;
    private readonly object _lock = new();

    public ResumeDataDTO? GetResume()
    {
        lock (_lock)
        {
            return _cache;
        }
    }

    public void SaveResume(ResumeDataDTO data)
    {
        lock (_lock)
        {
            _cache = data;
        }
    }
}
