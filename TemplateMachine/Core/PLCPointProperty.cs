using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TemplateMachine.Core
{
    public partial class PLCPointProperty : ObservableObject
    {
        // Singleton pattern
        private static PLCPointProperty _instance;
        public static PLCPointProperty Instance => _instance ??= new PLCPointProperty();

        private PLCPointProperty() { }

        // Properties bindings found in ViewA.xaml
        // These are examples based on the usage: Fill="{Binding Source={x:Static core:PLCPointProperty.Instance}, Path=CurrentUnloadingPier2_Status, ...}"

        [ObservableProperty] private int _currentUnloadingPier2_Status;
        [ObservableProperty] private int _currentUnloadingPier1_Status;
        [ObservableProperty] private int _currentUnhangingOKPier;
        [ObservableProperty] private int _currentPlaceNGPier;
        [ObservableProperty] private int _currentHangingOKPier;
        [ObservableProperty] private int _currentUnloadProductRobot_Status;
        [ObservableProperty] private int _currentLoadProductRobot_Status;
        [ObservableProperty] private int _currentUnloadFixtureRobot_Status;
        [ObservableProperty] private int _currentLoadFixtureRobot_Status;
        [ObservableProperty] private int _currentLoadingPier2_Status;
        [ObservableProperty] private int _currentLoadingPier1_Status;

    }
}
