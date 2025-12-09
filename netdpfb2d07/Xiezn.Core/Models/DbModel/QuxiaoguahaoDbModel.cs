using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SqlSugar;
using Newtonsoft.Json;

namespace Xiezn.Core.Models.DbModel
{
    /// <summary>
    ///	Desc: 取消挂号
    /// </summary>
    [SugarTable("quxiaoguahao")]
	public class QuxiaoguahaoDbModel
	{           
		/// <summary>
		/// Desc: 主键Id
		/// </summary>
		[SugarColumn(IsPrimaryKey = true, ColumnName = "id")]
		public long Id { get; set; }

		/// <summary>
		/// Desc: 科室名称
		/// </summary>
		[SugarColumn(ColumnName = "keshimingcheng")]
		public string Keshimingcheng { get; set; }

		/// <summary>
		/// Desc: 科室分类
		/// </summary>
		[SugarColumn(ColumnName = "keshifenlei")]
		public string Keshifenlei { get; set; }

		/// <summary>
		/// Desc: 头像
		/// </summary>
		[SugarColumn(ColumnName = "touxiang")]
		public string Touxiang { get; set; }

		/// <summary>
		/// Desc: 挂号费
		/// </summary>
        [SugarColumn(ColumnName = "guahaofei")]
		public int? Guahaofei { get; set; }

		/// <summary>
		/// Desc: 就诊日期
		/// </summary>
        [SugarColumn(ColumnName = "jiuzhenriqi")]
		public DateTime? Jiuzhenriqi { get; set; }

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
		/// Desc: 职称
		/// </summary>
		[SugarColumn(ColumnName = "zhicheng")]
		public string Zhicheng { get; set; }

		/// <summary>
		/// Desc: 取消时间
		/// </summary>
        [SugarColumn(ColumnName = "quxiaoshijian")]
		public DateTime? Quxiaoshijian { get; set; }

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
		/// Desc: 患者电话
		/// </summary>
		[SugarColumn(ColumnName = "huanzhedianhua")]
		public string Huanzhedianhua { get; set; }

		/// <summary>
		/// Desc: 年龄
		/// </summary>
		[SugarColumn(ColumnName = "nianling")]
		public string Nianling { get; set; }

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
		/// Desc: 是否支付
		/// </summary>
		[SugarColumn(ColumnName = "ispay")]
		public string Ispay { get; set; }

		/// <summary>
		/// Desc: 添加时间
		/// </summary>
		[SugarColumn(ColumnName = "addtime")]
		public DateTime? Addtime { get; set; } = DateTime.Now;

	}
}
