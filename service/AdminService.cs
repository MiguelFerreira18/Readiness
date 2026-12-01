using readiness.mapper;
using readiness.repository;

namespace readiness.service;


public interface IAdminService
{
    Task<bool> BlockUser(long userId);
    Task<bool> UnblockUser(long userId);
}


public class AdminService : IAdminService
{
    private readonly IAuthRepository _authRepository;

    public AdminService(IAuthRepository authRepository) => _authRepository = authRepository;

    
    public async Task<bool> BlockUser(long userId)
    {
        var user = await _authRepository.GetUserByIdAsync(userId);
        if (user is null) return false; //404
        await _authRepository.SetBlockStatus(true, user);
        return true;
    }
    
    public async Task<bool> UnblockUser(long userId)
    {
        var user = await _authRepository.GetUserByIdAsync(userId);
        if (user is null) return false; 
        await _authRepository.SetBlockStatus(false, user);
        return true;
    }

}