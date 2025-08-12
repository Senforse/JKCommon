using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity
{
    [SugarTable("devicerealpullcrystaldetail")]
    [SugarIndex("index_devicerealpullcrystaldetail_time", "RecordTime", OrderByType.Asc, false)]
    public class DevicerealPullCrystalDetailEntity
    {
        public int DetailType { get; set; }

        public DateTime RecordTime { get; set; }

        public float CrystalLength { get; set; }

        public int PreMode { get; set; }

        public int CurrentMode { get; set; }

        public int ProMode { get; set; }

        public int ExcerptCount { get; set; }

        public int DeviceId { get; set; }
    }
}
