using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SqlSugar;
using Newtonsoft.Json;

namespace Xiezn.Core.Models.DbModel
{
    /// <summary>
    ///	Desc: 书籍信息书签表
    /// </summary>
    [SugarTable("bookmarkshujixinxi")]
	public class BookmarkshujixinxiDbModel
	{           
		/// <summary>
		/// Desc: 主键Id
		/// </summary>
		[SugarColumn(IsPrimaryKey = true, ColumnName = "id")]
		public long Id { get; set; }

		/// <summary>
		/// Desc: 章节表id
		/// </summary>
        [SugarColumn(ColumnName = "chapterid")]
		public long? Chapterid { get; set; }

		/// <summary>
		/// Desc: 章节数
		/// </summary>
        [SugarColumn(ColumnName = "chapternum")]
		public int? Chapternum { get; set; }

		/// <summary>
		/// Desc: 章节标题
		/// </summary>
		[SugarColumn(ColumnName = "chaptertitle")]
		public string Chaptertitle { get; set; }

		/// <summary>
		/// Desc: 用户id
		/// </summary>
        [SugarColumn(ColumnName = "userid")]
		public long? Userid { get; set; }

		/// <summary>
		/// Desc: 进度
		/// </summary>
        [SugarColumn(ColumnName = "progress")]
		public int? Progress { get; set; }

		/// <summary>
		/// Desc: 添加时间
		/// </summary>
		[SugarColumn(ColumnName = "addtime")]
		public DateTime? Addtime { get; set; } = DateTime.Now;

	}
}
