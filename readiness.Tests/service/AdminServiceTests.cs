using Moq;
using Xunit;
using readiness.service;
using readiness.repository;

public class AdminServiceTests
{
    private readonly Mock<IAuthRepository> _mockRepo;
    private readonly AdminService _sut;

    public AdminServiceTests()
    {
        _mockRepo = new Mock<IAuthRepository>();
        _sut = new AdminService(_mockRepo.Object);
    }
    
    private static User CreateBlockedUser(long userId) =>
        new User { Id = userId, IsBlocked = true };
    
    private static User CreateUnblockedUser(long userId) =>
        new User { Id = userId, IsBlocked = false };

    [Fact]
    public async Task BlockUser_UserExists_CallsRepoWithTrue()
    {
        long targetUserId = 5L;
        var preTest = CreateUnblockedUser(targetUserId);
        
        _mockRepo.Setup(r => r.GetUserByIdAsync(targetUserId)).ReturnsAsync(preTest);
        
        var result = await _sut.BlockUser(targetUserId);

        Assert.True(result);
        _mockRepo.Verify(r => r.SetBlockStatus(true, preTest), Times.Once);
    }

    [Fact]
    public async Task BlockUser_UserDoesNotExist_ReturnsFalse()
    {
        long targetUserId = 5L;
        
        _mockRepo.Setup(r => r.GetUserByIdAsync(targetUserId)).ReturnsAsync((User?)null);
        
        var result = await _sut.BlockUser(targetUserId);

        Assert.False(result);
    }
    
    [Fact]
    public async Task UnblockUser_UserDoesNotExist_ReturnsFalse()
    {
        long targetUserId = 5L;
        
        _mockRepo.Setup(r => r.GetUserByIdAsync(targetUserId)).ReturnsAsync((User?)null);
        
        var result = await _sut.UnblockUser(targetUserId);

        Assert.False(result);
    }

    [Fact]
    public async Task UnblockUser_UserExists_CallsRepoWithFalse()
    {
        long targetUserId = 5L;
        var preTest = CreateBlockedUser(targetUserId);
        
        _mockRepo.Setup(r => r.GetUserByIdAsync(targetUserId)).ReturnsAsync(preTest);
        
        var result = await _sut.UnblockUser(targetUserId);
        
        Assert.True(result);
        _mockRepo.Verify(r => r.SetBlockStatus( false, preTest), Times.Once);
    }
}