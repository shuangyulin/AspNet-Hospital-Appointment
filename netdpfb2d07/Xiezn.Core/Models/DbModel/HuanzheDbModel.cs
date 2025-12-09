using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SqlSugar;
using Newtonsoft.Json;

namespace Xiezn.Core.Models.DbModel
{
    /// <summary>
    ///	Desc: 患者
    /// </summary>
    [SugarTable("huanzhe")]
	public class HuanzheDbModel
	{           
		/// <summary>
		/// Desc: 主键Id
		/// </summary>
		[SugarColumn(IsPrimaryKey = true, ColumnName = "id")]
		public long Id { get; set; }

		/// <summary>
		/// Desc: 患者账号
		/// </summary>
		[SugarColumn(ColumnName = "huanzhezhanghao")]
		public string Huanzhezhanghao { get; set; }

		/// <summary>
		/// Desc: 密码
		/// </summary>
		[SugarColumn(ColumnName = "mima")]
		public string Mima { get; set; }

		/// <summary>
		/// Desc: 头像
		/// </summary>
		[SugarColumn(ColumnName = "touxiang")]
		public string Touxiang { get; set; }

		/// <summary>
		/// Desc: 患者姓名
		/// </summary>
		[SugarColumn(ColumnName = "huanzhexingming")]
		public string Huanzhexingming { get; set; }

		/// <summary>
		/// Desc: 性别
		/// </summary>
		[SugarColumn(ColumnName = "xingbie")]
		public string Xingbie { get; set; }

		/// <summary>
		/// Desc: 患者电话
		/// </summary>
		[SugarColumn(ColumnName = "huanzhedianhua")]
		public string Huanzhedianhua { get; set; }

		/// <summary>
		/// Desc: 年龄
		/// </summary>
        [SugarColumn(ColumnName = "nianling")]
		public int? Nianling { get; set; }

		/// <summary>
		/// Desc: 就诊卡号
		/// </summary>
		[SugarColumn(ColumnName = "jiuzhenkahao")]
		public string Jiuzhenkahao { get; set; }

		/// <summary>
		/// Desc: 是否审核
		/// </summary>
		[SugarColumn(ColumnName = "sfsh")]
		public string Sfsh { get; set; }

		/// <summary>
		/// Desc: 审核回复
		/// </summary>
		[SugarColumn(ColumnName = "shhf")]
		public string Shhf { get; set; }

		/// <summary>
		/// Desc: 添加时间
		/// </summary>
		[SugarColumn(ColumnName = "addtime")]
		public DateTime? Addtime { get; set; } = DateTime.Now;

	}
}
