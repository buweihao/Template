namespace TemplateMachine.Services
{
    public interface ILoadingManager
    {
        void StartLoading(string text = "");
        void StopLoading();
    }
}
