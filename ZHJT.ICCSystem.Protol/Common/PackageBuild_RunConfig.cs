using Google.Protobuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.Protol.Common
{
    public class PackageBuild_RunConfig : PackageBuild_Base
    {
        public static byte[] createRunConfSeriesServerQueryIn(string pkgGuid, string userGuid, RunConfSeriesServerQueryIn param)
        {
            PkgRunConf package = new PkgRunConf();
            package.Opt = RunConfOpt.SeriesServerQueryIn;
            package.SeriesServerQueryIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.RunConfig, (IMessage)package);
        }

        public static byte[] createRunConfSeriesServerQueryOut(string pkgGuid, string userGuid, RunConfSeriesServerQueryOut param)
        {
            PkgRunConf package = new PkgRunConf();
            package.Opt = RunConfOpt.SeriesServerQueryOut;
            package.SeriesServerQueryOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.RunConfig, (IMessage)package);
        }

        public static byte[] createRunConfSeriesInfoQueryIn(string pkgGuid, string userGuid, RunConfSeriesInfoQueryIn param)
        {
            PkgRunConf package = new PkgRunConf();
            package.Opt = RunConfOpt.SeriesInfoQueryIn;
            package.SeriesInfoQueryIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.RunConfig, (IMessage)package);
        }

        public static byte[] createRunConfSeriesInfoQueryOut(string pkgGuid, string userGuid, RunConfSeriesInfoQueryOut param)
        {
            PkgRunConf package = new PkgRunConf();
            package.Opt = RunConfOpt.SeriesInfoQueryOut;
            package.SeriesInfoQueryOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.RunConfig, (IMessage)package);
        }
    }
}
