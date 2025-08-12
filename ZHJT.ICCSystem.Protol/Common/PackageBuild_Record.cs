using Google.Protobuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.Protol.Common
{
    public class PackageBuild_Record : PackageBuild_Base
    {
        // 记录批次查询
        public static byte[] createRecordDevLotQueryIn(string pkgGuid, string userGuid, RecordDevLotQueryIn param)
        {
            PkgRecord package = new PkgRecord();
            package.Opt = RecordOpt.DevLotQueryIn;
            package.DevLotQueryIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.Record, (IMessage)package);
        }

        public static byte[] createRecordDevLotQueryOut(string pkgGuid, string userGuid, RecordDevLotQueryOut param)
        {
            PkgRecord package = new PkgRecord();
            package.Opt = RecordOpt.DevLotQueryOut;
            package.DevLotQueryOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.Record, (IMessage)package);
        }


        // 生长记录按批次
        public static byte[] createRecordGrowLotQueryIn(string pkgGuid, string userGuid, RecordGrowLotQueryIn param)
        {
            PkgRecord package = new PkgRecord();
            package.Opt = RecordOpt.GrowLotQueryIn;
            package.GrowLotQueryIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.Record, (IMessage)package);
        }

        public static byte[] createRecordGrowLotQueryOut(string pkgGuid, string userGuid, RecordGrowLotQueryOut param)
        {
            PkgRecord package = new PkgRecord();
            package.Opt = RecordOpt.GrowLotQueryOut;
            package.GrowLotQueryOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.Record, (IMessage)package);
        }


        // 生长记录按时间
        public static byte[] createRecordGrowTimeQueryIn(string pkgGuid, string userGuid, RecordGrowTimeQueryIn param)
        {
            PkgRecord package = new PkgRecord();
            package.Opt = RecordOpt.GrowTimeQueryIn;
            package.GrowTimeQueryIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.Record, (IMessage)package);
        }

        public static byte[] createRecordGrowTimeQueryOut(string pkgGuid, string userGuid, RecordGrowTimeQueryOut param)
        {
            PkgRecord package = new PkgRecord();
            package.Opt = RecordOpt.GrowTimeQueryOut;
            package.GrowTimeQueryOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.Record, (IMessage)package);
        }


        // 历史数据按批次
        public static byte[] createRecordHisLotQueryIn(string pkgGuid, string userGuid, RecordHisLotQueryIn param)
        {
            PkgRecord package = new PkgRecord();
            package.Opt = RecordOpt.HisLotQueryIn;
            package.HisLotQueryIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.Record, (IMessage)package);
        }

        public static byte[] createRecordHisLotQueryOut(string pkgGuid, string userGuid, RecordHisLotQueryOut param)
        {
            PkgRecord package = new PkgRecord();
            package.Opt = RecordOpt.HisLotQueryOut;
            package.HisLotQueryOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.Record, (IMessage)package);
        }


        // 拉晶数据按批次               
        public static byte[] createRecordCrystalQueryIn(string pkgGuid, string userGuid, RecordCrystalQueryIn param)
        {
            PkgRecord package = new PkgRecord();
            package.Opt = RecordOpt.CrystalQueryIn;
            package.CrystalQueryIn = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.Record, (IMessage)package);
        }

        public static byte[] createRecordCrystalQueryOut(string pkgGuid, string userGuid, RecordCrystalQueryOut param)
        {
            PkgRecord package = new PkgRecord();
            package.Opt = RecordOpt.CrystalQueryOut;
            package.CrystalQueryOut = param;

            return BuildPackage(pkgGuid, userGuid,PkgOpt.Record, (IMessage)package);
        }
    }
}
