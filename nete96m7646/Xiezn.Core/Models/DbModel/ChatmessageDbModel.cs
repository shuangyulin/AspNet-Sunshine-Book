using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SqlSugar;
using Newtonsoft.Json;

namespace Xiezn.Core.Models.DbModel
{
    /// <summary>
    ///	Desc: 消息表
    /// </summary>
    [SugarTable("chatmessage")]
	public class ChatmessageDbModel
	{           
		/// <summary>
		/// Desc: 主键Id
		/// </summary>
		[SugarColumn(IsPrimaryKey = true, ColumnName = "id")]
		public long Id { get; set; }

		/// <summary>
		/// Desc: 用户ID
		/// </summary>
        [SugarColumn(ColumnName = "uid")]
		public long? Uid { get; set; }

		/// <summary>
		/// Desc: 好友用户ID
		/// </summary>
        [SugarColumn(ColumnName = "fid")]
		public long? Fid { get; set; }

		/// <summary>
		/// Desc: 内容
		/// </summary>
		[SugarColumn(ColumnName = "content")]
		public string Content { get; set; }

		/// <summary>
		/// Desc: 格式(1:文字，2:图片)
		/// </summary>
        [SugarColumn(ColumnName = "format")]
		public int? Format { get; set; }

		/// <summary>
		/// Desc: 消息已读(0:未读，1:已读)
		/// </summary>
        [SugarColumn(ColumnName = "isread")]
		public int? Isread { get; set; }

		/// <summary>
		/// Desc: 添加时间
		/// </summary>
		[SugarColumn(ColumnName = "addtime")]
		public DateTime? Addtime { get; set; } = DateTime.Now;

	}
}
