using Google.Protobuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.Protol.Common
{
    public class PackageBuild_Sys : PackageBuild_Base
    {
        public static byte[] createSysHeartBeat(string pkgGuid, string userGuid, SysHeartBeat param)
        {
            //PkgSys package = new PkgSys();
            //package.Opt = SysOpt.HeartBeat;
            //package.HeartBeat = param;

            //return BuildPackage(pkgGuid, userGuid, PkgOpt.Sys, (IMessage)package);
            return null;
        }

        public static byte[] createSysUserQueryIn(string pkgGuid, string userGuid, SysUserQueryIn param)
        {
            PkgSys package = new PkgSys();
            package.Opt = SysOpt.UserQueryIn;
            package.UserQueryIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.Sys, (IMessage)package);
        }

        public static byte[] createSysUserQueryOut(string pkgGuid, string userGuid, SysUserQueryOut param)
        {
            PkgSys package = new PkgSys();
            package.Opt = SysOpt.UserQueryOut;
            package.UserQueryOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.Sys, (IMessage)package);
        }

        public static byte[] createSysUserLoginIn(string pkgGuid, string userGuid, SysUserLoginIn param)
        {
            PkgSys package = new PkgSys();
            package.Opt = SysOpt.UserLoginIn;
            package.UserLoginIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.Sys, (IMessage)package);
        }

        public static byte[] createSysUserLoginOut(string pkgGuid, string userGuid, SysUserLoginOut param)
        {
            PkgSys package = new PkgSys();
            package.Opt = SysOpt.UserLoginOut;
            package.UserLoginOut = param;

            return BuildPackage(pkgGuid, userGuid, PkgOpt.Sys, (IMessage)package);
        }

        public static byte[] createSysUserLogoutIn(string pkgGuid, string userGuid, SysUserLogoutIn param)
        {
            PkgSys package = new PkgSys();
            package.Opt = SysOpt.UserLogoutIn;
            package.UserLogoutIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.Sys, (IMessage)package);
        }

        public static byte[] createSysUserLogoutOut(string pkgGuid, string userGuid, SysUserLogoutOut param)
        {
            PkgSys package = new PkgSys();
            package.Opt = SysOpt.UserLogoutOut;
            package.UserLogoutOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.Sys, (IMessage)package);
        }

        public static byte[] createSysUserModifyIn(string pkgGuid, string userGuid, SysUserModifyIn param)
        {
            PkgSys package = new PkgSys();
            package.Opt = SysOpt.UserModifyIn;
            package.UserModifyIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.Sys, (IMessage)package);
        }

        public static byte[] createSysUserModifyOut(string pkgGuid, string userGuid, SysUserModifyOut param)
        {
            PkgSys package = new PkgSys();
            package.Opt = SysOpt.UserModifyOut;
            package.UserModifyOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.Sys, (IMessage)package);
        }

        public static byte[] createSysUserRegIn(string pkgGuid, string userGuid, SysUserRegIn param)
        {
            PkgSys package = new PkgSys();
            package.Opt = SysOpt.UserRegIn;
            package.UserRegIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.Sys, (IMessage)package);
        }

        public static byte[] createSysUserRegOut(string pkgGuid, string userGuid, SysUserRegOut param)
        {
            PkgSys package = new PkgSys();
            package.Opt = SysOpt.UserRegOut;
            package.UserRegOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.Sys, (IMessage)package);
        }

        public static byte[] createSysUserUnRegIn(string pkgGuid, string userGuid, SysUserUnRegIn param)
        {
            PkgSys package = new PkgSys();
            package.Opt = SysOpt.UserUnRegIn;
            package.UserUnRegIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.Sys, (IMessage)package);
        }

        public static byte[] createSysUserUnRegOut(string pkgGuid, string userGuid, SysUserUnRegOut param)
        {
            PkgSys package = new PkgSys();
            package.Opt = SysOpt.UserUnRegOut;
            package.UserUnRegOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.Sys, (IMessage)package);
        }
    }
}
