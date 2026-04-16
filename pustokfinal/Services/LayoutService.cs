using WebAppPustok.Data;
using WebAppPustok.Models;

namespace WebAppPustok.Services
{
    public class LayoutService
        (WebAppPustokDbContext pustokAppDbContext)
    {
        private readonly WebAppPustokDbContext _pustokAppDbContext = pustokAppDbContext;
        public Dictionary<string, string> GetSettings()
        {
            return _pustokAppDbContext.Settings.ToDictionary(s => s.Key, s => s.Value);
        }
    }
}
