using System;
using System.IO;
using SqlSugar;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity
{
	[SugarTable("sopitem")]
	public class SopItem
	{
		public string FileName { get; set; }

		public string GroupName { get; set; }

		public string RecipeType { get; set; }

		public string Note { get; set; }

		public string Anthor { get; set; }

		public string Date { get; set; }

		public double MinWeight { get; set; }

		public double MaxWeight { get; set; }

		public byte[] Content { get; set; }

		public void SetContent(string filename)
		{
			using (FileStream fileStream = new FileStream(filename, FileMode.Open, FileAccess.Read))
			{
				Content = new byte[fileStream.Length];
				fileStream.Read(Content, 0, Convert.ToInt32(fileStream.Length));
			}
		}
	}
}
