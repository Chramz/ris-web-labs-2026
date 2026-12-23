using backend.Models;

namespace backend.Services;

public class AppInfoService : IAppInfoService
{
    public AppInfo GetInfo()
    {
        return new AppInfo
        {
            Name = "RIS Web API",
            Description = "Серверная часть информационной системы бронирования спортивного зала",
            Version = "1.0.0"
        };
    }
}