using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SqlSugar;
using Newtonsoft.Json;

namespace Xiezn.Core.Models.DbModel
{
    /// <summary>
    ///	Desc: 书籍信息评论表
    /// </summary>
    [SugarTable("discussshujixinxi")]
	public class DiscussshujixinxiDbModel
	{           
		/// <summary>
		/// Desc: 主键Id
		/// </summary>
		[SugarColumn(IsPrimaryKey = true, ColumnName = "id")]
		public long Id { get; set; }

		/// <summary>
		/// Desc: 关联表id
		/// </summary>
        [SugarColumn(ColumnName = "refid")]
		public long? Refid { get; set; }

		/// <summary>
		/// Desc: 用户id
		/// </summary>
        [SugarColumn(ColumnName = "userid")]
		public long? Userid { get; set; }

		/// <summary>
		/// Desc: 头像
		/// </summary>
		[SugarColumn(ColumnName = "avatarurl")]
		public string Avatarurl { get; set; }

		/// <summary>
		/// Desc: 用户名
		/// </summary>
		[SugarColumn(ColumnName = "nickname")]
		public string Nickname { get; set; }

		/// <summary>
		/// Desc: 评论内容
		/// </summary>
		[SugarColumn(ColumnName = "content")]
		public string Content { get; set; }

		/// <summary>
		/// Desc: 评分
		/// </summary>
        [SugarColumn(ColumnName = "score")]
		public double? Score { get; set; }

		/// <summary>
		/// Desc: 回复内容
		/// </summary>
		[SugarColumn(ColumnName = "reply")]
		public string Reply { get; set; }

		/// <summary>
		/// Desc: 赞
		/// </summary>
        [SugarColumn(ColumnName = "thumbsupnum")]
		public int? Thumbsupnum { get; set; }

		/// <summary>
		/// Desc: 踩
		/// </summary>
        [SugarColumn(ColumnName = "crazilynum")]
		public int? Crazilynum { get; set; }

		/// <summary>
		/// Desc: 置顶(1:置顶,0:非置顶)
		/// </summary>
        [SugarColumn(ColumnName = "istop")]
		public int? Istop { get; set; }

		/// <summary>
		/// Desc: 赞用户ids
		/// </summary>
		[SugarColumn(ColumnName = "tuserids")]
		public string Tuserids { get; set; }

		/// <summary>
		/// Desc: 踩用户ids
		/// </summary>
		[SugarColumn(ColumnName = "cuserids")]
		public string Cuserids { get; set; }

		/// <summary>
		/// Desc: 添加时间
		/// </summary>
		[SugarColumn(ColumnName = "addtime")]
		public DateTime? Addtime { get; set; } = DateTime.Now;

	}
}
