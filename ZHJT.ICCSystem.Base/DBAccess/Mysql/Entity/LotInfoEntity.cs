using System;
using SqlSugar;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity
{
	[SugarTable("lotinfo")]
	public class LotInfoEntity
	{
		[SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "id")]
		public int Id { get; set; }

		[SugarColumn(ColumnName = "deviceId")]
		public int DeviceId { get; set; }

		[SugarColumn(ColumnName = "lotNo")]
		public string LotNo { get; set; }

		[SugarColumn(ColumnName = "startDateTime")]
		public DateTime StartDateTime { get; set; }

		[SugarColumn(ColumnName = "endDateTime")]
		public DateTime EndDateTime { get; set; }

		[SugarColumn(ColumnName = "finishFlag")]
		public uint FinishFlag { get; set; }

		[SugarColumn(IsNullable = true)]
		public float CrucOuter { get; set; }

		[SugarColumn(IsNullable = true)]
		public float CrucWall { get; set; }

		[SugarColumn(IsNullable = true)]
		public float CrucHeight { get; set; }

		[SugarColumn(IsNullable = true, IsIgnore = true)]
		public int ThermalFieldSize { get; set; }

		[SugarColumn(IsNullable = true, IsIgnore = true)]
		public int CrystalBarSize { get; set; }

		[SugarColumn(DecimalDigits = 2, IsNullable = true, IsIgnore = true)]
		public double Ratio { get; set; }

		[SugarColumn(IsNullable = true, IsIgnore = true)]
		public string CrucFactory { get; set; }

		[SugarColumn(IsNullable = true, IsIgnore = true)]
		public string CrucNumber { get; set; }

		[SugarColumn(IsNullable = true, IsIgnore = true)]
		public string MaterialNumber { get; set; }

		[SugarColumn(IsNullable = true)]
		public bool IsStop { get; set; }

		[SugarColumn(IsNullable = true)]
		public DateTime StopTime { get; set; }

		[SugarColumn(IsNullable = true)]
		public float StopRunTime { get; set; }
	}
}
