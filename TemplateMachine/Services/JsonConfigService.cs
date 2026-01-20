using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace TemplateMachine.Services
{
    public class JsonConfigService : IConfigService
    {
        private readonly string _configPath;
        private JsonObject _configData;

        public JsonConfigService(string configPath = "Configs/config.json")
        {
            _configPath = configPath;
            Reload();
        }

        public string GetConfigValue(string key)
        {
            if (_configData != null && _configData.ContainsKey(key))
            {
                return _configData[key]?.ToString() ?? "";
            }
            return "";
        }

        public bool SetConfig(string key, string value)
        {
            if (_configData == null)
                _configData = new JsonObject();

            _configData[key] = value;

            try
            {
                // Ensure directory exists
                var dir = Path.GetDirectoryName(_configPath);
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                var options = new JsonSerializerOptions { WriteIndented = true };
                File.WriteAllText(_configPath, _configData.ToJsonString(options));
                return true;
            }
            catch
            {
                return false;
            }
        }

        public void Reload()
        {
            if (File.Exists(_configPath))
            {
                try
                {
                    var jsonString = File.ReadAllText(_configPath);
                    var node = JsonNode.Parse(jsonString);
                    if (node is JsonObject jsonObj)
                    {
                        _configData = jsonObj;
                    }
                    else
                    {
                        _configData = new JsonObject();
                    }
                }
                catch
                {
                    _configData = new JsonObject();
                }
            }
            else
            {
                _configData = new JsonObject();
                // Initialize defaults if needed?
            }
        }
    }
}
