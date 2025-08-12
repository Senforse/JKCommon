using System;
using SqlSugar;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity
{
	[SugarTable("sopgroup")]
	public class SopGroup
	{
		[SugarColumn(IsPrimaryKey = true)]
		public string Name { get; set; }

		public string PlcVersion { get; set; }

		public DateTime CreateTime { get; set; }

		public bool Enable { get; set; }
	}
}
