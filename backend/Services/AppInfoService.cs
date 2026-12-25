using backend.Models;

namespace backend.Services;

public class AppInfoService : IAppInfoService
{
    public AppInfo GetInfo()
    {
        return new AppInfo
        {
            Name = "Точка спорта — Web API",
            Description = "Серверная часть системы управления расписанием спортивного комплекса",
            Version = "2.0.0"
        };
    }
}