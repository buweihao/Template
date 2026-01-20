namespace TemplateMachine.Services
{
    public interface IConfigService
    {
        string GetConfigValue(string key);
        bool SetConfig(string key, string value);
        void Reload();
    }
}
