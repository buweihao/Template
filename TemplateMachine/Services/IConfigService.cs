namespace TemplateMachine.Services
{
    public interface IConfigService
    {
        string GetValue(string key);
        bool SetConfig(string key, string value);
        void Reload();
    }
}
