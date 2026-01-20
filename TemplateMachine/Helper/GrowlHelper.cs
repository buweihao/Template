using HandyControl.Controls;
using System.Windows;

namespace TemplateMachine.Helper
{
    public static class GrowlHelper
    {
        private const string Token = "GlobalGrowl";

        public static void Success(string msg, int time = 0) =>
            Application.Current.Dispatcher.Invoke(() =>
            {
                Growl.Success(new HandyControl.Data.GrowlInfo
                {
                    Message = msg,
                    Token = Token,
                    WaitTime = time,
                });
            });

        public static void Error(string msg, int time = 0) =>
                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            Growl.Error(new HandyControl.Data.GrowlInfo
                            {
                                Message = msg,
                                Token = Token,
                                WaitTime = time,
                            });
                        });
        public static void Info(string msg, int time = 0) =>
                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            Growl.Info(new HandyControl.Data.GrowlInfo
                            {
                                Message = msg,
                                Token = Token,
                                WaitTime = time,
                            });
                        });
        public static void Warning(string msg, int time = 0) =>
                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            Growl.Warning(new HandyControl.Data.GrowlInfo
                            {
                                Message = msg,
                                Token = Token,
                                WaitTime = time,
                            });
                        });
    }
}
