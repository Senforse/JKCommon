using System;
using SqlSugar;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity
{
	[SugarTable("crystalsnodeparam")]
	public class LotParam1
	{
		public int DeviceId { get; set; }

		public string LotNo { get; set; }

		public DateTime WeldStartTime { get; set; }

		public DateTime WeldEndTime { get; set; }

		[SugarColumn(IsIgnore = true)]
		public double WeldTime
		{
			get
			{
				return (WeldEndTime - WeldStartTime).TotalMinutes;
			}
		}

		[SugarColumn(IsNullable = true)]
		public DateTime? NeckStartTime { get; set; }

		[SugarColumn(IsNullable = true)]
		public DateTime? NeckEndTime { get; set; }

		[SugarColumn(IsIgnore = true)]
		public double NeckTime
		{
			get
			{
				if (!NeckEndTime.HasValue || !NeckStartTime.HasValue)
				{
					return 0.0;
				}
				return (NeckEndTime.Value - NeckStartTime.Value).TotalMinutes;
			}
		}

		[SugarColumn(IsNullable = true)]
		public DateTime? CrownStartTime { get; set; }

		[SugarColumn(IsNullable = true)]
		public DateTime? CrownEndTime { get; set; }

		[SugarColumn(IsIgnore = true)]
		public double CrownTime
		{
			get
			{
				if (!CrownEndTime.HasValue || !CrownStartTime.HasValue)
				{
					return 0.0;
				}
				return (CrownEndTime.Value - CrownStartTime.Value).TotalMinutes;
			}
		}

		[SugarColumn(IsNullable = true)]
		public DateTime? DiameterStartTime { get; set; }

		[SugarColumn(IsNullable = true)]
		public DateTime? DiameterEndTime { get; set; }

		[SugarColumn(IsIgnore = true)]
		public double DiameterTime
		{
			get
			{
				if (!DiameterEndTime.HasValue || !DiameterStartTime.HasValue)
				{
					return 0.0;
				}
				return (DiameterEndTime.Value - DiameterStartTime.Value).TotalMinutes;
			}
		}

		[SugarColumn(IsNullable = true)]
		public DateTime? WeldVacuumTime { get; set; }

		public int DiameterProMode { get; set; }

		public bool DiameterBroken { get; set; }

		public double DiameterLength { get; set; }

		public double DiameterSetOfSop { get; set; }

		public double WeldFeedWeight { get; set; }

		public int WeldPutCount { get; set; }

		public double DiameterStartDiameter { get; set; }

		public double WeldMaterialWeight { get; set; }

		public double DiameterMaterialWeight { get; set; }

		public double DiameterEndMaterialWeight { get; set; }
	}
}
