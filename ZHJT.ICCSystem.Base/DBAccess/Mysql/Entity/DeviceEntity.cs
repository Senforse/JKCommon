using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZHJT.ICCSystem.Base.DBAccess.Mysql;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity
{
    [SugarTable("t_jk_device")]
    [Serializable]
    public class DeviceEntity
    {

        [SugarColumn(ColumnName = "Id", IsPrimaryKey = true, IsIdentity = false)]
        public int Id { get; set; }
        [SugarColumn(ColumnName = "Name")]
        public string Name { get; set; }
        [SugarColumn(ColumnName = "DisplayName")]
        public string DisplayName { get; set; }
        [SugarColumn(ColumnName = "WorkShopId")]
        public int WorkShopId { get; set; }
        [SugarColumn(ColumnName = "DeviceTypeId")]
        public int DeviceTypeId { get; set; }
        [SugarColumn(ColumnName = "MachineryTypeId")]
        public int MachineryTypeId { get; set; }
        [SugarColumn(ColumnName = "Description")]
        public string Description { get; set; }
        [SugarColumn(ColumnName = "Address")]
        public string Address { get; set; }
        [SugarColumn(ColumnName = "IPCAddress")]
        public string IPCAddress { get; set; }
        [SugarColumn(ColumnName = "CommunicateRatio")]
        public float CommunicateRatio { get; set; }
        [SugarColumn(ColumnName = "RecordRatio")]
        public float RecordRatio { get; set; }
        [SugarColumn(ColumnName = "DeviceGroupId")]
        public int DeviceGroupId { get; set; }
        [SugarColumn(ColumnName = "StationId")]
        public int StationId { get; set; }
        [SugarColumn(ColumnName = "Version")]
        public string Version { get; set; }
        [SugarColumn(ColumnName = "Remark")]
        public string Remark { get; set; }
        [SugarColumn(ColumnName = "CcdRemark")]
        public string CcdRemark { get; set; }
        [SugarColumn(ColumnName = "PumpGroupId")]
        public int PumpGroupId { get; set; }
        [SugarColumn(ColumnName = "HotSpotType")]
        public int HotSpotType { get; set; }
        [SugarColumn(ColumnName = "ConnectType")]
        public int ConnectType { get; set; }
        [SugarColumn(ColumnName = "UpVersion")]
        public string UpVersion { get; set; }

        [SugarColumn(ColumnName = "HotSpotConfigId",DefaultValue = "0")]
        public int HotSpotConfigId { get; set; }
        [SugarColumn(ColumnName = "DiameterConfigId", DefaultValue = "0")]
        public int DiameterConfigId { get; set; }
        [SugarColumn(ColumnName = "CrucibleLife", DefaultValue = "0")]
        public int CrucibleLife { get; set; }
        [SugarColumn(ColumnName = "CrystalType")]
        public string CrystalType { get; set; }
        [SugarColumn(ColumnName = "SopGroupName")]
        public string SopGroupName { get; set; }
        [SugarColumn(ColumnName = "StartTypeId")]
        public int StartTypeId { get; set; }
        [SugarColumn(ColumnName = "CrucId")]
        public long CrucId { get; set; }
        [SugarColumn(ColumnName = "BrokenBractSetConfigId")]
        public int BrokenBractSetConfigId { get; set; }
    }
}
