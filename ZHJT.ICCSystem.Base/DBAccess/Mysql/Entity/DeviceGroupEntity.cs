using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity
{
    [SugarTable("t_jk_devicegroup")]
    [Serializable]
    public class DeviceGroupEntity
    {
        [SugarColumn(ColumnName = "Id", IsPrimaryKey = true, IsIdentity = false)]
        public int Id { get; set; }
        [SugarColumn(ColumnName = "Name")]
        public string SeriesName { get; set; }
        [SugarColumn(ColumnName = "DisplayName")]
        public string DisplayName { get; set; }
        [SugarColumn(ColumnName = "WorkShopId")]
        public int WorkShopId { get; set; }
        [SugarColumn(ColumnName = "DeviceCount")]
        public int DeviceCount { get; set; }
        [SugarColumn(ColumnName = "Description")]
        public string Description { get; set; }
  
        [SugarColumn(ColumnName = "IPAddress")]
        public string IPAddress { get; set; }

        [SugarColumn(ColumnName = "Enable")]
        public int Enable { get; set; }
        [SugarColumn(ColumnName = "ServerName")]
        public string ServerName { get; set; }

    }
}
