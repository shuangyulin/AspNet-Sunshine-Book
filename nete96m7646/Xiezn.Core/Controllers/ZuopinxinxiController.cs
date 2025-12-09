using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Xiezn.Core.Business.Services;
using Xiezn.Core.Common.Helpers;
using Xiezn.Core.Models;
using Xiezn.Core.Models.DbModel;
using Newtonsoft.Json.Linq;
using System.Net.Mail;
using System.Text;
using System.Net;
using NETCore.MailKit.Core;
using Microsoft.AspNetCore.Http;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using NPOI.HSSF.UserModel;
using Alipay.AopSdk.Core;
using Xiezn.Core.Models.ConfModel;
using Alipay.AopSdk.Core.Domain;
using Alipay.AopSdk.Core.Request;
using AlibabaCloud.SDK.Dysmsapi20170525.Models;
using Xiezn.Core.Models.ViewModel;
using Newtonsoft.Json;
using System.Net.Http;
using System.Web;
using System.Linq.Expressions;
using StackExchange.Redis;


namespace Xiezn.Core.Controllers
{
    /// <summary>
    /// 作品信息相关接口
    /// </summary>
    [Route("[controller]/[action]")]
    public class ZuopinxinxiController : Controller
    {
        private readonly IHostingEnvironment _hostingEnvironment;
        private readonly string _savePath;
        private readonly long _uid;
        private readonly string _role;
        private readonly ZuopinxinxiService _bll;
        private readonly IEmailService _EmailService;
        private readonly ConfigService _configBLL;

        /// <summary>
        /// 构造函数
        /// </summary>
        public ZuopinxinxiController(IHostingEnvironment hostingEnvironment, IEmailService emailService)
        {
            try
            {
                _hostingEnvironment = hostingEnvironment;
                _savePath = _hostingEnvironment.WebRootPath + Path.DirectorySeparatorChar + ConfigHelper.GetConfig("SchemaName") + Path.DirectorySeparatorChar + "upload" + Path.DirectorySeparatorChar;
                if (CacheHelper.TokenModel != null)
                {
                    _uid = CacheHelper.TokenModel.Uid;
                    _role = CacheHelper.TokenModel.Role;
                }

                _EmailService = emailService;
                _configBLL = new ConfigService();
            }
            catch
            {
                _uid = 0;
                _role = "游客";
            }

            _hostingEnvironment = hostingEnvironment;
            _savePath = _hostingEnvironment.WebRootPath + Path.DirectorySeparatorChar + ConfigHelper.GetConfig("SchemaName") + Path.DirectorySeparatorChar + "upload" + Path.DirectorySeparatorChar;
            _bll = new ZuopinxinxiService();
        }


        /// <summary>
        /// 分页接口
        /// </summary>
        /// <param name="page">当前页</param>
        /// <param name="limit">每页记录的长度</param>
        /// <param name="sort">排序字段</param>
        /// <param name="order">升序（默认asc）</param>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "Admin,Client")]
        public JsonResult Page(int page = 1, int limit = 10, string sort = "id", string order = "asc")
        {
            try
            {
            	List<IConditionalModel> conModels = new List<IConditionalModel>();
                List<String> jujianList = new List<string>();

                if(CacheHelper.TokenModel != null && CacheHelper.TokenModel.Tablename == "yonghu") {
                    conModels.Add(new ConditionalModel() { FieldName = "zhanghao", ConditionalType = ConditionalType.Equal, FieldValue = CacheHelper.TokenModel.Uname.ToString() });
                }
                string sfsh = HttpContext.Request.Query["sfsh"].ToString();
                if (!string.IsNullOrEmpty(sfsh))
                {
                    conModels.Add(new ConditionalModel() { FieldName = "sfsh", ConditionalType = ConditionalType.Equal, FieldValue = sfsh });
                }
				ZuopinxinxiDbModel entityObj = new ZuopinxinxiDbModel();
				var hasProperty = entityObj.GetType().GetProperty(System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(CacheHelper.TokenModel.UNickname));
				if (_role != "Admin" && hasProperty != null)
				{
					conModels.Add(new ConditionalModel() { FieldName = CacheHelper.TokenModel.UNickname, ConditionalType = ConditionalType.Equal, FieldValue = CacheHelper.TokenModel.Uname });
				}
                var mingcheng = HttpContext.Request.Query["mingcheng"].ToString();
                if (!string.IsNullOrEmpty(mingcheng))
                {
                    if (mingcheng.Contains("%"))
                    {
                        conModels.Add(new ConditionalModel() { FieldName = "mingcheng", ConditionalType = ConditionalType.Like, FieldValue = mingcheng });
                    }
                    else
                    {
                        conModels.Add(new ConditionalModel() { FieldName = "mingcheng", ConditionalType = ConditionalType.Equal, FieldValue = mingcheng });
                    }
                }
                var shujifenlei = HttpContext.Request.Query["shujifenlei"].ToString();
                if (!string.IsNullOrEmpty(shujifenlei))
                {
                    if (shujifenlei.Contains("%"))
                    {
                        conModels.Add(new ConditionalModel() { FieldName = "shujifenlei", ConditionalType = ConditionalType.Like, FieldValue = shujifenlei });
                    }
                    else
                    {
                        conModels.Add(new ConditionalModel() { FieldName = "shujifenlei", ConditionalType = ConditionalType.Equal, FieldValue = shujifenlei });
                    }
                }
                var xingming = HttpContext.Request.Query["xingming"].ToString();
                if (!string.IsNullOrEmpty(xingming))
                {
                    if (xingming.Contains("%"))
                    {
                        conModels.Add(new ConditionalModel() { FieldName = "xingming", ConditionalType = ConditionalType.Like, FieldValue = xingming });
                    }
                    else
                    {
                        conModels.Add(new ConditionalModel() { FieldName = "xingming", ConditionalType = ConditionalType.Equal, FieldValue = xingming });
                    }
                }

                foreach (var queryString in HttpContext.Request.Query)
                {
                    var key = queryString.Key;
                    var values = queryString.Value;
                    if (key != "vipread" && key != "page" && key != "limit" && key!="" && key!="sort" && key!="order" && !jujianList.Contains(key))
                    {
                        bool isContains = conModels.Any(model =>
                        {
                            return ((ConditionalModel)model).FieldName == key;
                        });
                        if (!isContains)
                        {
                             if (values.ToString().Contains("%"))
                            {
                                conModels.Add(new ConditionalModel() { FieldName = key, ConditionalType = ConditionalType.Like, FieldValue = values });
                            }else{
                                conModels.Add(new ConditionalModel() { FieldName = key, ConditionalType = ConditionalType.Equal, FieldValue = values });
                            }
                        }
                    }
                }
                return Json(_bll.GetPageList(page, limit, sort, order, conModels));
            }
            catch (Exception ex)
            {
                return Json(new { Code = 500, Msg = ex.Message });
            }
        }


        /// 查询单条记录
        [HttpGet]
        public JsonResult Query()
        {
            try
            {
                List<IConditionalModel> conModels = new List<IConditionalModel>();
                ParameterExpression parameter = Expression.Parameter(typeof(ZuopinxinxiDbModel), "x");
            
                var expressions = new List<BinaryExpression>();
                foreach (var queryString in HttpContext.Request.Query)
                {
                    var key = queryString.Key;
                    var values = queryString.Value.FirstOrDefault();
                    MemberExpression member = Expression.Property(parameter, key);
                    ConstantExpression constant = Expression.Constant(values);
                    BinaryExpression equal = Expression.Equal(member, constant);
                    expressions.Add(equal);
                }
                BinaryExpression combined = null;
                foreach (var expression in expressions)
                {
                    if (combined == null)
                    {
                        combined = expression;
                    }
                    else
                    {
                        combined = Expression.And(combined, expression);
                    }
                }
            
                Expression<Func<ZuopinxinxiDbModel, bool>> lambda = Expression.Lambda<Func<ZuopinxinxiDbModel, bool>>(combined, parameter);
            
                ZuopinxinxiDbModel zuopinxinxiModel = _bll.BaseGetSingle(lambda);
            
                return Json(new { Code = 0, Data = zuopinxinxiModel});
            }
            catch (Exception ex)
            {
                return Json(new { Code = 500, Msg = ex.Message });
            }
        }

        /// <summary>
        /// 分页接口
        /// </summary>
        /// <param name="page">当前页</param>
        /// <param name="limit">每页记录的长度</param>
        /// <param name="sort">排序字段</param>
        /// <param name="order">升序（默认asc）</param>
        /// <returns></returns>
        [HttpGet]
        public JsonResult List(int page = 1, int limit = 10, string sort = "id", string order = "asc")
        {
            try
            {
                List<IConditionalModel> conModels = new List<IConditionalModel>();
                List<String> jujianList = new List<string>();
                string sfsh = HttpContext.Request.Query["sfsh"].ToString();
                if (!string.IsNullOrEmpty(sfsh))
                {
                    conModels.Add(new ConditionalModel() { FieldName = "sfsh", ConditionalType = ConditionalType.Equal, FieldValue = sfsh });
                }
                var mingcheng = HttpContext.Request.Query["mingcheng"].ToString();
				if (!string.IsNullOrEmpty(mingcheng))
                {
                    if (mingcheng.Contains("%"))
                    {
                        conModels.Add(new ConditionalModel() { FieldName = "mingcheng", ConditionalType = ConditionalType.Like, FieldValue = mingcheng });
                    }
                    else
                    {
                        conModels.Add(new ConditionalModel() { FieldName = "mingcheng", ConditionalType = ConditionalType.Equal, FieldValue = mingcheng });
                    }
                }
                var shujifenlei = HttpContext.Request.Query["shujifenlei"].ToString();
				if (!string.IsNullOrEmpty(shujifenlei))
                {
                    if (shujifenlei.Contains("%"))
                    {
                        conModels.Add(new ConditionalModel() { FieldName = "shujifenlei", ConditionalType = ConditionalType.Like, FieldValue = shujifenlei });
                    }
                    else
                    {
                        conModels.Add(new ConditionalModel() { FieldName = "shujifenlei", ConditionalType = ConditionalType.Equal, FieldValue = shujifenlei });
                    }
                }
                var xingming = HttpContext.Request.Query["xingming"].ToString();
				if (!string.IsNullOrEmpty(xingming))
                {
                    if (xingming.Contains("%"))
                    {
                        conModels.Add(new ConditionalModel() { FieldName = "xingming", ConditionalType = ConditionalType.Like, FieldValue = xingming });
                    }
                    else
                    {
                        conModels.Add(new ConditionalModel() { FieldName = "xingming", ConditionalType = ConditionalType.Equal, FieldValue = xingming });
                    }
                }

                Dictionary<string, string> filterPairs = new Dictionary<string, string>();
                foreach (var queryString in HttpContext.Request.Query)
                {
                    var key = queryString.Key;
                    var values = queryString.Value;
                    if (key != "vipread" && key != "page" && key != "limit" && key!="" && key!="sort" && key!="order" && !jujianList.Contains(key))
                    {
                        // 将字符串的第一个字符转换为大写
                        if (!string.IsNullOrEmpty(key))
                        {
                            char[] charArray = key.ToCharArray();
                            charArray[0] = char.ToUpper(charArray[0]);
                            var newKey = new string(charArray);

                            if (typeof(ZuopinxinxiDbModel).GetProperty(newKey) == null) {
                                continue;
                            }
                        }
                        var hasKey = false;
                        foreach (var model in conModels)  
                        {  
                            ConditionalModel conditionalModelClass = model as ConditionalModel;
                            if (conditionalModelClass!=null && conditionalModelClass.FieldName == key)  
                            {  
                                hasKey =true;  
                            }  
                        }
                        if (hasKey==false){
                            conModels.Add(new ConditionalModel() { FieldName = key, ConditionalType = ConditionalType.Equal, FieldValue = values });
                        }
                    }
                }
                return Json(_bll.GetPageList(page, limit, sort, order, conModels));
            }
            catch (Exception ex)
            {
                return Json(new { Code = 500, Msg = ex.Message });
            }
        }

        /// <summary>
        /// 保存接口
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "Admin,Client")]
        public JsonResult Save([FromBody] ZuopinxinxiDbModel entity)
        {
            try
            {
                Random rd = new Random();
                int i = rd.Next(0, 1000000000);
                entity.Id = DateTime.Now.Ticks / 100000 + i;
                if (_bll.BaseInsert(entity) > 0)
                {
                    return Json(new { Code = 0, Msg = "添加成功！",Data=entity.Id });
                }

                return Json(new { Code = -1, Msg = "添加失败！" });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 500, Msg = ex.Message });
            }
        }

        /// <summary>
        /// 保存接口
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult Add([FromBody] ZuopinxinxiDbModel entity)
        {
            try
            {

                Random rd = new Random();
                int i = rd.Next(0, 1000000000);
                entity.Id = DateTime.Now.Ticks / 100000 + i;
                if (_bll.BaseInsert(entity) > 0)
                {
                    return Json(new { Code = 0, Msg = "添加成功！",Data=entity.Id });
                }

                return Json(new { Code = -1, Msg = "添加失败！" });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 500, Msg = ex.Message });
            }
        }

        /// <summary>
        /// 更新接口
        /// </summary>
        /// <param name="entity">更新实体对象</param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "Admin,Client")]
        public JsonResult Update([FromBody] ZuopinxinxiDbModel entity)
        {

            try
            {
                if (_bll.BaseUpdate(entity))
                {
                    return Json(new { Code = 0, Msg = "编辑成功！" });
                }

                return Json(new { Code = -1, Msg = "编辑失败！" });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 500, Msg = ex.Message });
            }
        }

        /// <summary>
        /// 删除接口
        /// </summary>
        /// <param name="ids">主键int[]</param>
        /// <returns></returns>
        [HttpPost]
        //[Authorize(Roles = "Admin,Client")]
        public JsonResult Delete([FromBody] dynamic[] ids)
        {
            try
            {
                if (_bll.BaseDels(ids))
                {
                    return Json(new { Code = 0, Msg = "删除成功！" });
                }

                return Json(new { Code = -1, Msg = "删除失败！" });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 500, Msg = ex.Message });
            }
        }

        /// <summary>
        /// 详情接口
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        [HttpPost("{id}")]
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Client")]
        public JsonResult Info(long id)
        {
            try
            {
                ZuopinxinxiDbModel infoData = _bll.BaseGetById(id);
                return Json(new { Code = 0, Data = infoData });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 500, Msg = ex.Message });
            }
        }

        /// <summary>
        /// 详情接口
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        [HttpPost("{id}")]
        [HttpGet("{id}")]
        public JsonResult Detail(long id)
        {
            try
            {
                ZuopinxinxiDbModel detailData = _bll.BaseGetById(id);

                return Json(new { Code = 0, Data = detailData });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 500, Msg = ex.Message });
            }
        }

        /// <summary>
        /// 赞、踩接口
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="type">type=1 赞；type=2 踩</param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public JsonResult Thumbsup(long id, int type)
        {
            try
            {
                if (_bll.Thumbsup(id, type) > 0)
                {
                    return Json(new { Code = 0, Msg = "操作成功！" });
                }
                return Json(new { Code = 500, Msg = "操作失败！" });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 500, Msg = ex.Message });
            }
        }
        





        /// <summary>
        /// 按值统计接口
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <param name="xColumnName">列名</param>
        /// <param name="yColumnName">列名</param>
        /// <returns></returns>
        [HttpGet("{xColumnName}/{yColumnName}")]
        public JsonResult Value(string xColumnName, string yColumnName)
        {
            try
            {
                string where = " WHERE 1 = 1 ";
                string tableName = CacheHelper.TokenModel.Tablename;
                if (CacheHelper.TokenModel.Role == "Client" && tableName == "yonghu")
                {
                    where += " AND zhanghao = '" + CacheHelper.TokenModel.Uname.ToString() + "' ";
                }
                List<dynamic> res = _bll.Common("zuopinxinxi", xColumnName, yColumnName, 0, "value", 0, 0, where);
                string order = HttpContext.Request.Query["order"].ToString();
                int limit = HttpContext.Request.Query["limit"].ObjToInt();
                if ("desc" ==order) { 
                    res = res.OrderByDescending(item => ((IDictionary<string, object>)item)["total"].ObjToInt()).ToList();
                }
                if ("asc" ==order) { 
                    res = res.OrderBy(item => ((IDictionary<string, object>)item)["total"].ObjToInt()).ToList();
                }

                if (limit > 0 && limit < res.Count) {
                    res = res.Take(limit).ToList();
                }
                return Json(new { Code = 0, Data = res});
            }
            catch (Exception ex)
            {
                return Json(new { Code = 500, Msg = ex.Message });
            }
        }

        /// <summary>
        /// 按时间统计类型接口
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <param name="xColumnName">列名</param>
        /// <param name="yColumnName">列名</param>
        /// <param name="timeStatType">类型</param>
        /// <returns></returns>
        [HttpGet("{xColumnName}/{yColumnName}/{timeStatType}")]
        public JsonResult Value(string xColumnName, string yColumnName, string timeStatType)
        {
            try
            {
                string where = " WHERE 1 = 1 ";
                string tableName = CacheHelper.TokenModel.Tablename;
                if (CacheHelper.TokenModel != null && CacheHelper.TokenModel.Role == "Client" && tableName == "yonghu")
                {
                    where += " AND zhanghao = '" + CacheHelper.TokenModel.Uname.ToString() + "' ";
                }
                List<dynamic> res = _bll.StatDate("zuopinxinxi", xColumnName, yColumnName, timeStatType, where);
                string order = HttpContext.Request.Query["order"].ToString();
                int limit = HttpContext.Request.Query["limit"].ObjToInt();
                if ("desc" ==order) { 
                    res = res.OrderByDescending(item => ((IDictionary<string, object>)item)["total"].ObjToInt()).ToList();
                }
                if ("asc" ==order) { 
                    res = res.OrderBy(item => ((IDictionary<string, object>)item)["total"].ObjToInt()).ToList();
                }

                if (limit > 0 && limit < res.Count) {
                    res = res.Take(limit).ToList();
                }
                return Json(new { Code = 0, Data = res });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 500, Msg = ex.Message });
            }
        }

        /// <summary>
        /// 按时间统计类型接口(多)
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <param name="xColumnName">列名</param>
        /// <returns></returns>
        [HttpGet("{xColumnName}")]
        public JsonResult valueMul(string xColumnName)
        {
            try
            {
                string yColumnNameMul = HttpContext.Request.Query["yColumnNameMul"].ToString();
                string where = " WHERE 1 = 1 ";
                if (CacheHelper.TokenModel != null && CacheHelper.TokenModel.Role == "Client")
                {
                    where += " AND zhanghao = '" + CacheHelper.TokenModel.Uname.ToString() + "' ";
                }
                // 创建一个 List 对象
                List<List<dynamic>> total = new List<List<dynamic>>();

                foreach (var item in yColumnNameMul.Split(","))
                {
                    List<dynamic> itemList = _bll.Common("zuopinxinxi", xColumnName, item, 0,"value",0,0, where);
                    // 创建一个 Dictionary 对象，表示数组中的每个元素
                    List<dynamic> element = new List<dynamic>();
                    foreach(var i in itemList)
                    {
                        element.Add(i);
                    }
                    total.Add(element);
                }

                return Json(new { Code = 0, Data = total });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 500, Msg = ex.Message });
            }
        }

        /// <summary>
        /// 按时间统计类型接口(多)
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <param name="xColumnName">列名</param>
        /// <param name="yColumnName">列名</param>
        /// <param name="timeStatType">类型</param>
        /// <returns></returns>
        [HttpGet("{xColumnName}/{timeStatType}")]
        public JsonResult valueMul(string xColumnName, string timeStatType)
        {
            try
            {
                string yColumnNameMul = HttpContext.Request.Query["yColumnNameMul"].ToString();
                string where = " WHERE 1 = 1 ";
                if (CacheHelper.TokenModel != null && CacheHelper.TokenModel.Role == "Client")
                {
                    where += " AND zhanghao = '" + CacheHelper.TokenModel.Uname.ToString() + "' ";
                }
                // 创建一个 List 对象
                List<List<dynamic>> total = new List<List<dynamic>>();

                foreach (var item in yColumnNameMul.Split(","))
                {
                    List<dynamic> itemList =  _bll.StatDate("zuopinxinxi", xColumnName, item, timeStatType, where);
                    // 创建一个 Dictionary 对象，表示数组中的每个元素
                    List<dynamic> element = new List<dynamic>();
                    foreach(var i in itemList)
                    {
                        element.Add(i);
                    }
                    total.Add(element);
                }

                return Json(new { Code = 0, Data = total });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 500, Msg = ex.Message });
            }
        }

        /// <summary>
        /// 类别统计接口
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <param name="columnName">列名</param>
        /// <returns></returns>
        [HttpGet("{columnName}")]
        public JsonResult Group(string columnName)
        {
            try
            {
                string where = " WHERE 1 = 1 ";
                if (CacheHelper.TokenModel != null && CacheHelper.TokenModel.Role == "Client" && CacheHelper.TokenModel.Tablename == "yonghu")
                {
                    where += " AND zhanghao = '" + CacheHelper.TokenModel.Uname.ToString() + "' ";
                }
                List<dynamic> res = _bll.Common("zuopinxinxi", columnName, "", 0, "group", 0, 0, where);
                string order = HttpContext.Request.Query["order"].ToString();
                int limit = HttpContext.Request.Query["limit"].ObjToInt();
                if ("desc" ==order) { 
                    res = res.OrderByDescending(item => ((IDictionary<string, object>)item)["total"].ObjToInt()).ToList();
                }
                if ("asc" ==order) { 
                    res = res.OrderBy(item => ((IDictionary<string, object>)item)["total"].ObjToInt()).ToList();
                }

                if (limit > 0 && limit < res.Count) {
                    res = res.Take(limit).ToList();
                }
                return Json(new { Code = 0, Data = res });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 500, Msg = ex.Message });
            }
        }















        /// <summary>
        /// 批量审核接口
        /// </summary>
        /// <param name="ids">主键int[]</param>
        /// <returns></returns>
        [HttpPost]
        //[Authorize(Roles = "Admin,Client")]
        public JsonResult ShBatch([FromBody] dynamic[] ids)
        {
            try
            {
                string sfsh = HttpContext.Request.Query["sfsh"].ToString();
                string shhf = HttpContext.Request.Query["shhf"].ToString();
                foreach (var id in ids)
                {
                    ZuopinxinxiDbModel data = _bll.BaseGetById(id);
                    data.Sfsh = sfsh;
                    data.Shhf = shhf;
                    _bll.BaseUpdate(data);

                }

                return Json(new { Code = 0, Msg = "审核成功！" });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 500, Msg = ex.Message });
            }
        }


        /// <summary>
        /// 分页接口
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public JsonResult Lists()
        {
            try
            {
                return Json(new { Code = 0, Data = _bll.BaseGetList(t => true) });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 500, Msg = ex.Message });
            }
        }



    }
}
