using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SqlSugar;
using Newtonsoft.Json;

namespace Xiezn.Core.Models.DbModel
{
    /// <summary>
    ///	Desc: 好友表
    /// </summary>
    [SugarTable("friend")]
	public class FriendDbModel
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
		/// Desc: 名称
		/// </summary>
		[SugarColumn(ColumnName = "name")]
		public string Name { get; set; }

		/// <summary>
		/// Desc: 图片
		/// </summary>
		[SugarColumn(ColumnName = "picture")]
		public string Picture { get; set; }

		/// <summary>
		/// Desc: 角色
		/// </summary>
		[SugarColumn(ColumnName = "role")]
		public string Role { get; set; }

		/// <summary>
		/// Desc: 表名
		/// </summary>
		[SugarColumn(ColumnName = "tablename")]
		public string Tablename { get; set; }

		/// <summary>
		/// Desc: 别名
		/// </summary>
		[SugarColumn(ColumnName = "alias")]
		public string Alias { get; set; }

		/// <summary>
		/// Desc: 类型(0:好友申请，1:好友，2:消息)
		/// </summary>
        [SugarColumn(ColumnName = "type")]
		public int? Type { get; set; }

		/// <summary>
		/// Desc: 添加时间
		/// </summary>
		[SugarColumn(ColumnName = "addtime")]
		public DateTime? Addtime { get; set; } = DateTime.Now;

	}
}
