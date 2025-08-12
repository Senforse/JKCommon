using System;
using SqlSugar;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity
{
	[SugarTable("op_bodygrowthitem")]
	[SugarIndex("index_bodygrowthitem_lotno", "LotNo", OrderByType.Asc, false)]
	[SugarIndex("index_bodygrowthitem_feedindex", "FeedIndex", OrderByType.Asc, false)]
	public class BodyGrowthItem
	{
		[SugarColumn(IsPrimaryKey = true)]
		public int DeviceId { get; set; }

		[SugarColumn(IsPrimaryKey = true)]
		public string LotNo { get; set; }

		[SugarColumn(IsPrimaryKey = true)]
		public int FeedIndex { get; set; }

		[SugarColumn(IsPrimaryKey = true)]
		public DateTime DiameterStartTime { get; set; }

		public DateTime DiameterEndTime { get; set; }

		[SugarColumn(IsIgnore = true)]
		public double DiameterTime
		{
			get
			{
				return (DiameterEndTime - DiameterStartTime).TotalSeconds;
			}
		}

		public double DiameterLength { get; set; }

		public double LengthOfMinSpeedSet { get; set; }

		public double MinSpeedSet { get; set; }

		public double BreakStartLength { get; set; }

		public bool IsBreakBorken { get; set; }

		public int ModeAfterDiameter { get; set; } = -1;


		public DateTime TailGrowthStartTime { get; set; }

		public DateTime TailGrowthEndTime { get; set; }

		[SugarColumn(IsIgnore = true)]
		public double TailGrowthTime
		{
			get
			{
				return (TailGrowthEndTime - TailGrowthStartTime).TotalSeconds;
			}
		}

		public bool IsBroken { get; set; }

		public BrokenTypeEnum BrokenType { get; set; }
	}
}
