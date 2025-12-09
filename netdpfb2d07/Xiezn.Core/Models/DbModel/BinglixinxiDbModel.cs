using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SqlSugar;
using Newtonsoft.Json;

namespace Xiezn.Core.Models.DbModel
{
    /// <summary>
    ///	Desc: 病历信息
    /// </summary>
    [SugarTable("binglixinxi")]
	public class BinglixinxiDbModel
	{           
		/// <summary>
		/// Desc: 主键Id
		/// </summary>
		[SugarColumn(IsPrimaryKey = true, ColumnName = "id")]
		public long Id { get; set; }

		/// <summary>
		/// Desc: 病历编号
		/// </summary>
		[SugarColumn(ColumnName = "binglibianhao")]
		public string Binglibianhao { get; set; }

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
		/// Desc: 图片
		/// </summary>
		[SugarColumn(ColumnName = "tupian")]
		public string Tupian { get; set; }

		/// <summary>
		/// Desc: 病历报告
		/// </summary>
		[SugarColumn(ColumnName = "binglibaogao")]
		public string Binglibaogao { get; set; }

		/// <summary>
		/// Desc: 检查报告
		/// </summary>
		[SugarColumn(ColumnName = "jianchabaogao")]
		public string Jianchabaogao { get; set; }

		/// <summary>
		/// Desc: 化验报告
		/// </summary>
		[SugarColumn(ColumnName = "huayanbaogao")]
		public string Huayanbaogao { get; set; }

		/// <summary>
		/// Desc: 医嘱
		/// </summary>
		[SugarColumn(ColumnName = "yizhu")]
		public string Yizhu { get; set; }

		/// <summary>
		/// Desc: 治疗方案
		/// </summary>
		[SugarColumn(ColumnName = "zhiliaofangan")]
		public string Zhiliaofangan { get; set; }

		/// <summary>
		/// Desc: 记录时间
		/// </summary>
        [SugarColumn(ColumnName = "jilushijian")]
		public DateTime? Jilushijian { get; set; }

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
		/// Desc: 跨表用户id
		/// </summary>
        [SugarColumn(ColumnName = "crossuserid")]
		public long? Crossuserid { get; set; }

		/// <summary>
		/// Desc: 跨表主键id
		/// </summary>
        [SugarColumn(ColumnName = "crossrefid")]
		public long? Crossrefid { get; set; }

		/// <summary>
		/// Desc: 添加时间
		/// </summary>
		[SugarColumn(ColumnName = "addtime")]
		public DateTime? Addtime { get; set; } = DateTime.Now;

	}
}
