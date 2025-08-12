using Google.Protobuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.Protol.Common
{
    public class PackageBuild_Publish : PackageBuild_Base
    {
        //PackageBuild_Base _base;
        public static byte[] createPublishRealTime(string pkgGuid, string userGuid, PublishRealTime param)
        {
            PkgPublish package = new PkgPublish();
            package.Opt = PublishOpt.RealTime;
            package.RealTime = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.Publish, (IMessage)package);
        }

        public static byte[] createPublishCCDImage(string pkgGuid, string userGuid, PublishCCDImage param)
        {
            PkgPublish package = new PkgPublish();
            package.Opt = PublishOpt.Ccdimage;
            package.CcdImage = param;
            PackageBuild_Base _base = new PackageBuild_Base();
            return BuildPackage(pkgGuid, userGuid,PkgOpt.Publish, (IMessage)package);
            //return _base.BuildPackageDynamic(userGuid, PkgOpt.Publish, (IMessage)package);
        }

        public static byte[] createPublishAlarm(string pkgGuid, string userGuid, PublishAlarm param)
        {
            PkgPublish package = new PkgPublish();
            package.Opt = PublishOpt.Alarm;
            package.Alarm = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.Publish, (IMessage)package);
        }

        public static byte[] createPublishGI(string pkgGuid, string userGuid, PublishGI param)
        {
            PkgPublish package = new PkgPublish();
            package.Opt = PublishOpt.Gi;
            package.Gi = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.Publish, (IMessage)package);
        }
    }
}
