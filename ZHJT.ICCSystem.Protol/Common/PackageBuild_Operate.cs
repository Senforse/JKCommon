using Google.Protobuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.Protol.Common
{
    public class PackageBuild_Operate : PackageBuild_Base
    {
        public static byte[] createOperateAlarmInfoIn(string pkgGuid, string userGuid, OperateAlarmInfoIn param)
        {
            PkgOperate package = new PkgOperate();
            package.Opt = OperateOpt.AlarmInfoIn;
            package.AlarmInfoIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.Operate, (IMessage)package);
        }

        public static byte[] createCallBackAlarmInfoOut(string pkgGuid, string userGuid, OperateAlarmInfoOut param)
        {
            PkgOperate package = new PkgOperate();
            package.Opt = OperateOpt.AlarmInfoOut;
            package.AlarmInfoOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.Operate, (IMessage)package);
        }


        // 注册注销设备
        public static byte[] createOperatePublishRegIn(string pkgGuid, string userGuid, OperatePublishRegIn param)
        {
            PkgOperate package = new PkgOperate();
            package.Opt = OperateOpt.PublishRegIn;
            package.PublishRegIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.Operate, (IMessage)package);
        }

        public static byte[] createOperatePublishRegOut(string pkgGuid, string userGuid, OperatePublishRegOut param)
        {
            PkgOperate package = new PkgOperate();
            package.Opt = OperateOpt.PublishRegOut;
            package.PublishRegOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.Operate, (IMessage)package);
        }


        // 读取数据点
        public static byte[] createOperatePointReadIn(string pkgGuid, string userGuid, OperatePointReadIn param)
        {
            PkgOperate package = new PkgOperate();
            package.Opt = OperateOpt.PointReadIn;
            package.PointReadIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.Operate, (IMessage)package);
        }

        public static byte[] createOperatePointReadOut(string pkgGuid, string userGuid, OperatePointReadOut param)
        {
            PkgOperate package = new PkgOperate();
            package.Opt = OperateOpt.PointReadOut;
            package.PointReadOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.Operate, (IMessage)package);
        }

        // 写入数据点
        public static byte[] createOperatePointWriteIn(string pkgGuid, string userGuid, OperatePointWriteIn param)
        {
            PkgOperate package = new PkgOperate();
            package.Opt = OperateOpt.PointWriteIn;
            package.PointWriteIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.Operate, (IMessage)package);
        }

        public static byte[] createOperatePointWriteOut(string pkgGuid, string userGuid, OperatePointWriteOut param)
        {
            PkgOperate package = new PkgOperate();
            package.Opt = OperateOpt.PointWriteOut;
            package.PointWriteOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.Operate, (IMessage)package);
        }

        // 写入设备备注
        public static byte[] createOperateDevRemarkIn(string pkgGuid, string userGuid, OperateDevRemarkIn param)
        {
            PkgOperate package = new PkgOperate();
            package.Opt = OperateOpt.DevRemarkIn;
            package.DevRemarkIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.Operate, (IMessage)package);
        }

        public static byte[] createOperateDevRemarkOut(string pkgGuid, string userGuid, OperateDevRemarkOut param)
        {
            PkgOperate package = new PkgOperate();
            package.Opt = OperateOpt.DevRemarkOut;
            package.DevRemarkOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.Operate, (IMessage)package);
        }
    }
}
