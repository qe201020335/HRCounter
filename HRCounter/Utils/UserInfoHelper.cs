using System;
using System.Threading;
using System.Threading.Tasks;
using IPA.Logging;
using SiraUtil.Zenject;
using Zenject;

namespace HRCounter.Utils;

internal class UserInfoHelper : IAsyncInitializable
{
    private const int RETRY = 5;

    [Inject]
    private readonly Logger _logger = null!;

    public UserInfo? UserInfo { get; private set; }

    Task IAsyncInitializable.InitializeAsync(CancellationToken token) => LoadUserInfo();

    private Task LoadUserInfo()
    {
        // IPlatformUserModel was removed in Beat Saber 1.44.1
        _logger.Warn("IPlatformUserModel is not available in this game version; user info is disabled");
        return Task.CompletedTask;
    }
}
