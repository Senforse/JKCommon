using Google.Protobuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.Protol.Common
{
    public class PackageBuild_SysConfig : PackageBuild_Base
    {
        // 模式颜色配置
        public static byte[] createSysConfModeColorQueryIn(string pkgGuid, string userGuid, SysConfModeColorQueryIn param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.ModeColorQueryIn;
            package.ModeColorQueryIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }

        public static byte[] createSysConfModeColorQueryOut(string pkgGuid, string userGuid, SysConfModeColorQueryOut param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.ModeColorQueryOut;
            package.ModeColorQueryOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }

        public static byte[] createSysConfModeColorSaveIn(string pkgGuid, string userGuid, SysConfModeColorSaveIn param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.ModeColorSaveIn;
            package.ModeColorSaveIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }

        public static byte[] createSysConfModeColorSaveOut(string pkgGuid, string userGuid, SysConfModeColorSaveOut param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.ModeColorSaveOut;
            package.ModeColorSaveOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }


        // CCD配置
        public static byte[] createSysConfCCDConfigQueryIn(string pkgGuid, string userGuid, SysConfCCDConfigQueryIn param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.CcdconfigQueryIn;
            package.CcdConfigQueryIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }

        public static byte[] createSysConfCCDConfigQueryOut(string pkgGuid, string userGuid, SysConfCCDConfigQueryOut param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.CcdconfigQueryOut;
            package.CcdConfigQueryOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }

        public static byte[] createSysConfCCDConfigSaveIn(string pkgGuid, string userGuid, SysConfCCDConfigSaveIn param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.CcdconfigSaveIn;
            package.CcdConfigSaveIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }

        public static byte[] createSysConfCCDConfigSaveOut(string pkgGuid, string userGuid, SysConfCCDConfigSaveOut param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.CcdconfigSaveOut;
            package.CcdConfigSaveOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }

        // CCD参数配置查询
        public static byte[] createSysConfCCDParamQueryIn(string pkgGuid, string userGuid, SysConfCCDParamQueryIn param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.CcdparamQueryIn;
            package.CcdParamQueryIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }

        public static byte[] createSysConfCCDParamQueryOut(string pkgGuid, string userGuid, SysConfCCDParamQueryOut param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.CcdparamQueryOut;
            package.CcdParamQueryOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }

        // 设备配置
        public static byte[] createSysConfDevConfQueryIn(string pkgGuid, string userGuid, SysConfDevConfQueryIn param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.DevConfQueryIn;
            package.DevConfQueryIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }

        public static byte[] createSysConfDevConfQueryOut(string pkgGuid, string userGuid, SysConfDevConfQueryOut param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.DevConfQueryOut;
            package.DevConfQueryOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }

        public static byte[] createSysConfDevConfSaveIn(string pkgGuid, string userGuid, SysConfDevConfSaveIn param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.DevConfSaveIn;
            package.DevConfSaveIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }

        public static byte[] createSysConfDevConfSaveOut(string pkgGuid, string userGuid, SysConfDevConfSaveOut param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.DevConfSaveOut;
            package.DevConfSaveOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }

        // 设备类型配置               
        public static byte[] createSysConfDevTypeQueryIn(string pkgGuid, string userGuid, SysConfDevTypeQueryIn param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.DevTypeQueryIn;
            package.DevTypeQueryIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }

        public static byte[] createSysConfDevTypeQueryOut(string pkgGuid, string userGuid, SysConfDevTypeQueryOut param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.DevTypeQueryOut;
            package.DevTypeQueryOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }

        public static byte[] createSysConfDevTypeSaveIn(string pkgGuid, string userGuid, SysConfDevTypeSaveIn param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.DevTypeSaveIn;
            package.DevTypeSaveIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }

        public static byte[] createSysConfDevTypeSaveOut(string pkgGuid, string userGuid, SysConfDevTypeSaveOut param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.DevTypeSaveOut;
            package.DevTypeSaveOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }


        // 设备直径参数配置
        public static byte[] createSysConfDevDiameterQueryIn(string pkgGuid, string userGuid, SysConfDevDiameterQueryIn param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.DevDiameterQueryIn;
            package.DevDiameterQueryIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }

        public static byte[] createSysConfDevDiameterQueryOut(string pkgGuid, string userGuid, SysConfDevDiameterQueryOut param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.DevDiameterQueryOut;
            package.DevDiameterQueryOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }

        public static byte[] createSysConfDevDiameterSaveIn(string pkgGuid, string userGuid, SysConfDevDiameterSaveIn param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.DevDiameterSaveIn;
            package.DevDiameterSaveIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }

        public static byte[] createSysConfDevDiameterSaveOut(string pkgGuid, string userGuid, SysConfDevDiameterSaveOut param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.DevDiameterSaveOut;
            package.DevDiameterSaveOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }


        // 设备热场参数配置  
        public static byte[] createSysConfDevHotZoneQueryIn(string pkgGuid, string userGuid, SysConfDevHotZoneQueryIn param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.DevHotZoneQueryIn;
            package.DevHotZoneQueryIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }

        public static byte[] createSysConfDevHotZoneQueryOut(string pkgGuid, string userGuid, SysConfDevHotZoneQueryOut param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.DevHotZoneQueryOut;
            package.DevHotZoneQueryOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }

        public static byte[] createSysConfDevHotZoneSaveIn(string pkgGuid, string userGuid, SysConfDevHotZoneSaveIn param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.DevHotZoneSaveIn;
            package.DevHotZoneSaveIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }

        public static byte[] createSysConfDevHotZoneSaveOut(string pkgGuid, string userGuid, SysConfDevHotZoneSaveOut param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.DevHotZoneSaveOut;
            package.DevHotZoneSaveOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }


        // 设备断苞参数配置 
        public static byte[] createSysConfDevBrokenBudQueryIn(string pkgGuid, string userGuid, SysConfDevBrokenBudQueryIn param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.DevBrokenBudQueryIn;
            package.DevBrokenBudQueryIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }

        public static byte[] createSysConfDevBrokenBudQueryOut(string pkgGuid, string userGuid, SysConfDevBrokenBudQueryOut param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.DevBrokenBudQueryOut;
            package.DevBrokenBudQueryOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }

        public static byte[] createSysConfDevBrokenBudSaveIn(string pkgGuid, string userGuid, SysConfDevBrokenBudSaveIn param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.DevBrokenBudSaveIn;
            package.DevBrokenBudSaveIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }

        public static byte[] createSysConfDevBrokenBudSaveOut(string pkgGuid, string userGuid, SysConfDevBrokenBudSaveOut param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.DevBrokenBudSaveOut;
            package.DevBrokenBudSaveOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }

        // 设备实时数据点配置 
        public static byte[] createSysConfRealTimePointsQueryIn(string pkgGuid, string userGuid, SysConfRealTimePointsQueryIn param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.RealTimePointsQueryIn;
            package.RealTimePointsQueryIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }

        public static byte[] createSysConfRealTimePointsQueryOut(string pkgGuid, string userGuid, SysConfRealTimePointsQueryOut param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.RealTimePointsQueryOut;
            package.RealTimePointsQueryOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }

        public static byte[] createSysConfRealTimePointsSaveIn(string pkgGuid, string userGuid, SysConfRealTimePointsSaveIn param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.RealTimePointsSaveIn;
            package.RealTimePointsSaveIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }

        public static byte[] createSysConfRealTimePointsSaveOut(string pkgGuid, string userGuid, SysConfRealTimePointsSaveOut param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.RealTimePointsSaveOut;
            package.RealTimePointsSaveOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }


        // 报警信息配置
        public static byte[] createSysConfAlarmInfoQueryIn(string pkgGuid, string userGuid, SysConfAlarmInfoQueryIn param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.AlarmInfoQueryIn;
            package.AlarmInfoQueryIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }

        public static byte[] createSysConfAlarmInfoQueryOut(string pkgGuid, string userGuid, SysConfAlarmInfoQueryOut param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.AlarmInfoQueryOut;
            package.AlarmInfoQueryOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }

        public static byte[] createSysConfAlarmInfoSaveIn(string pkgGuid, string userGuid, SysConfAlarmInfoSaveIn param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.AlarmInfoSaveIn;
            package.AlarmInfoSaveIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }

        public static byte[] createSysConfAlarmInfoSaveOut(string pkgGuid, string userGuid, SysConfAlarmInfoSaveOut param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.AlarmInfoSaveOut;
            package.AlarmInfoSaveOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }

        // 设备分组配置 
        public static byte[] createSysConfDevGroupQueryIn(string pkgGuid, string userGuid, SysConfDevGroupQueryIn param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.DevGroupQueryIn;
            package.DevGroupQueryIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }

        public static byte[] createSysConfDevGroupQueryOut(string pkgGuid, string userGuid, SysConfDevGroupQueryOut param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.DevGroupQueryOut;
            package.DevGroupQueryOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }

        public static byte[] createSysConfDevGroupSaveIn(string pkgGuid, string userGuid, SysConfDevGroupSaveIn param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.DevGroupSaveIn;
            package.DevGroupSaveIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }

        public static byte[] createSysConfDevGroupSaveOut(string pkgGuid, string userGuid, SysConfDevGroupSaveOut param)
        {
            PkgSysConf package = new PkgSysConf();
            package.Opt = SysConfOpt.DevGroupSaveOut;
            package.DevGroupSaveOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.SysConf, (IMessage)package);
        }
    }
}
