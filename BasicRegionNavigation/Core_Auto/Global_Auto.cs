using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Text;
using MyDatabase;

namespace Core
{
    public static partial class Global
    {
        #region PLC Definitions
        public static IModbusService _1UnLoadModuleAPLCModbus;
        public static IModbusService _1UnLoadModuleBPLCModbus;
        public static IModbusService _1DropModuleA_Hang_FlipperPLCModbus;
        public static IModbusService _1DropModuleBPLCModbus;
        #endregion

        public static void InitPLC(int maxModules)
        {
            manager.CloseAll();
            if (maxModules >= 1)
            {
                manager.AddTcp("_1UnLoadModuleA", "10.120.217.120", 5000);
                //manager.AddTcp("_1UnLoadModuleA", "127.0.0.1", 5000);
                _1UnLoadModuleAPLCModbus = Global.manager.GetService("_1UnLoadModuleA");
                manager.AddTcp("_1UnLoadModuleB", "10.120.217.122", 5000);
                _1UnLoadModuleBPLCModbus = Global.manager.GetService("_1UnLoadModuleB");
                manager.AddTcp("_1DropModuleA_Hang_Flipper", "10.120.217.124", 5000);
                //manager.AddTcp("_1DropModuleA_Hang_Flipper", "127.0.0.1", 5000);
                _1DropModuleA_Hang_FlipperPLCModbus = Global.manager.GetService("_1DropModuleA_Hang_Flipper");
                manager.AddTcp("_1DropModuleB", "10.120.217.125", 5000);
                _1DropModuleBPLCModbus = Global.manager.GetService("_1DropModuleB");
            }
        }

        #region Database Init
        public static IRepository<UnLoadModuleA_PeriodAbs_500> repo_UnLoadModuleA_PeriodAbs_500;
        public static IRepository<UnLoadModuleA_PeriodAbs_0_501> repo_UnLoadModuleA_PeriodAbs_0_501;
        public static IRepository<UnLoadModuleA_PeriodAbs_0_5> repo_UnLoadModuleA_PeriodAbs_0_5;
        public static IRepository<UnLoadModuleB_PeriodAbs_500> repo_UnLoadModuleB_PeriodAbs_500;
        public static IRepository<UnLoadModuleB_PeriodAbs_0_501> repo_UnLoadModuleB_PeriodAbs_0_501;
        public static IRepository<DropModuleA_Hang_Flipper_PeriodAbs_500> repo_DropModuleA_Hang_Flipper_PeriodAbs_500;
        public static IRepository<DropModuleA_Hang_Flipper_PeriodAbs_499> repo_DropModuleA_Hang_Flipper_PeriodAbs_499;
        public static IRepository<DropModuleA_Hang_Flipper_PeriodAbs_0_5> repo_DropModuleA_Hang_Flipper_PeriodAbs_0_5;
        public static IRepository<DropModuleA_Hang_Flipper_PeriodAbs_0_501> repo_DropModuleA_Hang_Flipper_PeriodAbs_0_501;
        public static IRepository<DropModuleA_Hang_Flipper_PeriodAbs_0_502> repo_DropModuleA_Hang_Flipper_PeriodAbs_0_502;
        public static IRepository<DropModuleB_PeriodAbs_0_5> repo_DropModuleB_PeriodAbs_0_5;

        public static void SQLInit_Auto()
        {
            //databaseHelper = new DatabaseHelper(GetValue("ConnectionStrings"), new[]
            //{
            //    typeof(UnLoadModuleA_PeriodAbs_500),
            //    typeof(UnLoadModuleA_PeriodAbs_0_501),
            //    typeof(UnLoadModuleA_PeriodAbs_0_5),
            //    typeof(UnLoadModuleB_PeriodAbs_500),
            //    typeof(UnLoadModuleB_PeriodAbs_0_501),
            //    typeof(DropModuleA_Hang_Flipper_PeriodAbs_500),
            //    typeof(DropModuleA_Hang_Flipper_PeriodAbs_499),
            //    typeof(DropModuleA_Hang_Flipper_PeriodAbs_0_5),
            //    typeof(DropModuleA_Hang_Flipper_PeriodAbs_0_501),
            //    typeof(DropModuleA_Hang_Flipper_PeriodAbs_0_502),
            //    typeof(DropModuleB_PeriodAbs_0_5),
            //});

            //repo_UnLoadModuleA_PeriodAbs_500 = databaseHelper.GetRepo<UnLoadModuleA_PeriodAbs_500>();
            //repo_UnLoadModuleA_PeriodAbs_0_501 = databaseHelper.GetRepo<UnLoadModuleA_PeriodAbs_0_501>();
            //repo_UnLoadModuleA_PeriodAbs_0_5 = databaseHelper.GetRepo<UnLoadModuleA_PeriodAbs_0_5>();
            //repo_UnLoadModuleB_PeriodAbs_500 = databaseHelper.GetRepo<UnLoadModuleB_PeriodAbs_500>();
            //repo_UnLoadModuleB_PeriodAbs_0_501 = databaseHelper.GetRepo<UnLoadModuleB_PeriodAbs_0_501>();
            //repo_DropModuleA_Hang_Flipper_PeriodAbs_500 = databaseHelper.GetRepo<DropModuleA_Hang_Flipper_PeriodAbs_500>();
            //repo_DropModuleA_Hang_Flipper_PeriodAbs_499 = databaseHelper.GetRepo<DropModuleA_Hang_Flipper_PeriodAbs_499>();
            //repo_DropModuleA_Hang_Flipper_PeriodAbs_0_5 = databaseHelper.GetRepo<DropModuleA_Hang_Flipper_PeriodAbs_0_5>();
            //repo_DropModuleA_Hang_Flipper_PeriodAbs_0_501 = databaseHelper.GetRepo<DropModuleA_Hang_Flipper_PeriodAbs_0_501>();
            //repo_DropModuleA_Hang_Flipper_PeriodAbs_0_502 = databaseHelper.GetRepo<DropModuleA_Hang_Flipper_PeriodAbs_0_502>();
            //repo_DropModuleB_PeriodAbs_0_5 = databaseHelper.GetRepo<DropModuleB_PeriodAbs_0_5>();
        }
        #endregion
    }
}