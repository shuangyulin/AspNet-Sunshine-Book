using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SqlSugar;
using Newtonsoft.Json;

namespace Xiezn.Core.Models.DbModel
{
    /// <summary>
    ///	Desc: 书籍信息
    /// </summary>
    [SugarTable("shujixinxi")]
	public class ShujixinxiDbModel
	{           
		/// <summary>
		/// Desc: 主键Id
		/// </summary>
		[SugarColumn(IsPrimaryKey = true, ColumnName = "id")]
		public long Id { get; set; }

		/// <summary>
		/// Desc: 书名
		/// </summary>
		[SugarColumn(ColumnName = "shuming")]
		public string Shuming { get; set; }

		/// <summary>
		/// Desc: 封面
		/// </summary>
		[SugarColumn(ColumnName = "fengmian")]
		public string Fengmian { get; set; }

		/// <summary>
		/// Desc: ISBN号
		/// </summary>
		[SugarColumn(ColumnName = "bianhao")]
		public string Bianhao { get; set; }

		/// <summary>
		/// Desc: 书籍分类
		/// </summary>
		[SugarColumn(ColumnName = "shujifenlei")]
		public string Shujifenlei { get; set; }

		/// <summary>
		/// Desc: 包装
		/// </summary>
		[SugarColumn(ColumnName = "baozhuang")]
		public string Baozhuang { get; set; }

		/// <summary>
		/// Desc: 国家及地区
		/// </summary>
		[SugarColumn(ColumnName = "guojiajidiqu")]
		public string Guojiajidiqu { get; set; }

		/// <summary>
		/// Desc: 出版日期
		/// </summary>
        [SugarColumn(ColumnName = "chubanriqi")]
		[JsonConverter(typeof(Common.Helpers.DateFormatConverter), "yyyy-MM-dd")]
		public DateTime Chubanriqi { get; set; }

		/// <summary>
		/// Desc: 字数
		/// </summary>
		[SugarColumn(ColumnName = "zishu")]
		public string Zishu { get; set; }

		/// <summary>
		/// Desc: 作者
		/// </summary>
		[SugarColumn(ColumnName = "zuozhe")]
		public string Zuozhe { get; set; }

		/// <summary>
		/// Desc: 出版社
		/// </summary>
		[SugarColumn(ColumnName = "chubanshe")]
		public string Chubanshe { get; set; }

		/// <summary>
		/// Desc: 图书简介
		/// </summary>
		[SugarColumn(ColumnName = "tushujianjie")]
		public string Tushujianjie { get; set; }

		/// <summary>
		/// Desc: 图书详情
		/// </summary>
		[SugarColumn(ColumnName = "tushuxiangqing")]
		public string Tushuxiangqing { get; set; }

		/// <summary>
		/// Desc: 发布日期
		/// </summary>
        [SugarColumn(ColumnName = "faburiqi")]
		[JsonConverter(typeof(Common.Helpers.DateFormatConverter), "yyyy-MM-dd")]
		public DateTime Faburiqi { get; set; }

		/// <summary>
		/// Desc: 单限
		/// </summary>
        [SugarColumn(ColumnName = "onelimittimes")]
		public int? Onelimittimes { get; set; }

		/// <summary>
		/// Desc: 库存
		/// </summary>
        [SugarColumn(ColumnName = "alllimittimes")]
		public int? Alllimittimes { get; set; }

		/// <summary>
		/// Desc: 最近点击时间
		/// </summary>
        [SugarColumn(ColumnName = "clicktime")]
		public DateTime? Clicktime { get; set; }

		/// <summary>
		/// Desc: 点击次数
		/// </summary>
        [SugarColumn(ColumnName = "clicknum")]
		public int? Clicknum { get; set; }

		/// <summary>
		/// Desc: 评论数
		/// </summary>
        [SugarColumn(ColumnName = "discussnum")]
		public int? Discussnum { get; set; }

		/// <summary>
		/// Desc: 评分
		/// </summary>
        [SugarColumn(ColumnName = "totalscore")]
		public double? Totalscore { get; set; }

		/// <summary>
		/// Desc: 积分
		/// </summary>
        [SugarColumn(ColumnName = "jf")]
		public int? Jf { get; set; }

		/// <summary>
		/// Desc: 价格
		/// </summary>
        [SugarColumn(ColumnName = "price")]
		public double? Price { get; set; }

		/// <summary>
		/// Desc: 是否上架(1:上架，0:下架)
		/// </summary>
        [SugarColumn(ColumnName = "onshelves")]
		public int? Onshelves { get; set; }

		/// <summary>
		/// Desc: 会员价
		/// </summary>
        [SugarColumn(ColumnName = "vipprice")]
		public double? Vipprice { get; set; }

		/// <summary>
		/// Desc: 收藏数
		/// </summary>
        [SugarColumn(ColumnName = "storeupnum")]
		public int? Storeupnum { get; set; }

		/// <summary>
		/// Desc: 添加时间
		/// </summary>
		[SugarColumn(ColumnName = "addtime")]
		public DateTime? Addtime { get; set; } = DateTime.Now;

	}
}
