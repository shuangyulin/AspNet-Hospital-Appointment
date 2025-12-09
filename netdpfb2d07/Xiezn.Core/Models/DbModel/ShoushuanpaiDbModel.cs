using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SqlSugar;
using Newtonsoft.Json;

namespace Xiezn.Core.Models.DbModel
{
    /// <summary>
    ///	Desc: 手术安排
    /// </summary>
    [SugarTable("shoushuanpai")]
	public class ShoushuanpaiDbModel
	{           
		/// <summary>
		/// Desc: 主键Id
		/// </summary>
		[SugarColumn(IsPrimaryKey = true, ColumnName = "id")]
		public long Id { get; set; }

		/// <summary>
		/// Desc: 手术名称
		/// </summary>
		[SugarColumn(ColumnName = "shoushumingcheng")]
		public string Shoushumingcheng { get; set; }

		/// <summary>
		/// Desc: 手术室
		/// </summary>
		[SugarColumn(ColumnName = "shoushushi")]
		public string Shoushushi { get; set; }

		/// <summary>
		/// Desc: 图片
		/// </summary>
		[SugarColumn(ColumnName = "tupian")]
		public string Tupian { get; set; }

		/// <summary>
		/// Desc: 台次
		/// </summary>
        [SugarColumn(ColumnName = "taici")]
		public int? Taici { get; set; }

		/// <summary>
		/// Desc: 手术时间
		/// </summary>
        [SugarColumn(ColumnName = "shoushushijian")]
		public DateTime? Shoushushijian { get; set; }

		/// <summary>
		/// Desc: 安排时间
		/// </summary>
        [SugarColumn(ColumnName = "anpaishijian")]
		[JsonConverter(typeof(Common.Helpers.DateFormatConverter), "yyyy-MM-dd")]
		public DateTime Anpaishijian { get; set; }

		/// <summary>
		/// Desc: 医生账号
		/// </summary>
		[SugarColumn(ColumnName = "yishengzhanghao")]
		public string Yishengzhanghao { get; set; }

		/// <summary>
		/// Desc: 医生姓名
		/// </summary>
		[SugarColumn(ColumnName = "yishengxingming")]
		public string Yishengxingming { get; set; }

		/// <summary>
		/// Desc: 科室名称
		/// </summary>
		[SugarColumn(ColumnName = "keshimingcheng")]
		public string Keshimingcheng { get; set; }

		/// <summary>
		/// Desc: 患者账号
		/// </summary>
		[SugarColumn(ColumnName = "huanzhezhanghao")]
		public string Huanzhezhanghao { get; set; }

		/// <summary>
		/// Desc: 患者姓名
		/// </summary>
		[SugarColumn(ColumnName = "huanzhexingming")]
		public string Huanzhexingming { get; set; }

		/// <summary>
		/// Desc: 就诊卡号
		/// </summary>
		[SugarColumn(ColumnName = "jiuzhenkahao")]
		public string Jiuzhenkahao { get; set; }

		/// <summary>
		/// Desc: 添加时间
		/// </summary>
		[SugarColumn(ColumnName = "addtime")]
		public DateTime? Addtime { get; set; } = DateTime.Now;

	}
}
