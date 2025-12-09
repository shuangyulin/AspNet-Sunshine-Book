using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SqlSugar;
using Newtonsoft.Json;

namespace Xiezn.Core.Models.DbModel
{
    /// <summary>
    ///	Desc: 充值记录表
    /// </summary>
    [SugarTable("chargerecord")]
	public class ChargerecordDbModel
	{           
		/// <summary>
		/// Desc: 主键Id
		/// </summary>
		[SugarColumn(IsPrimaryKey = true, ColumnName = "id")]
		public long Id { get; set; }

		/// <summary>
		/// Desc: 用户id
		/// </summary>
        [SugarColumn(ColumnName = "userid")]
		public long? Userid { get; set; }

		/// <summary>
		/// Desc: 用户名
		/// </summary>
		[SugarColumn(ColumnName = "username")]
		public string Username { get; set; }

		/// <summary>
		/// Desc: 角色
		/// </summary>
		[SugarColumn(ColumnName = "role")]
		public string Role { get; set; }

		/// <summary>
		/// Desc: 金额
		/// </summary>
        [SugarColumn(ColumnName = "amount")]
		public double? Amount { get; set; }

		/// <summary>
		/// Desc: 添加时间
		/// </summary>
		[SugarColumn(ColumnName = "addtime")]
		public DateTime? Addtime { get; set; } = DateTime.Now;

	}
}
