using System;
using SqlSugar;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity
{
	[SugarTable("soptodevice")]
	public class SopToDevice
	{
		[SugarColumn(IsPrimaryKey = true)]
		public int DeviceId { get; set; }

		public string GroupName { get; set; }

		public DateTime CreateTime { get; set; }

		public string PlcVersion { get; set; }
	}
}
