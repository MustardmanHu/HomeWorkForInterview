using Dapper;
using HomeworkForInterview.Repository.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace HomeworkForInterview.Repository.Repository
{
    public interface IEmployeeRepository
    {
        /// <summary>
        /// 取得Employee搜尋結果總筆數
        /// </summary>
        /// <param name="name"></param>
        /// <param name="employeeID"></param>
        /// <param name="city"></param>
        /// <param name="country"></param>
        /// <returns></returns>
        Task<int> CountData(string name, int employeeID, string city, string country);
        /// <summary>
        /// 新增員工資料
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Task<bool> CreateEmpData(EmployeeModel model);
        /// <summary>
        /// 刪除員工資料
        /// </summary>
        /// <param name="employeeId"></param>
        /// <returns></returns>
        Task<bool> DeleteEmpData(int employeeId);

        /// <summary>
        /// 透過ID取得員工資料
        /// </summary>
        /// <param name="employeeid"></param>
        /// <returns></returns>
        Task<EmployeeModel> GetEmpDataById(int employeeid);
        /// <summary>
        /// 取得Employee搜尋結果
        /// </summary>
        /// <param name="name"></param>
        /// <param name="employeeID"></param>
        /// <param name="city"></param>
        /// <param name="country"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        Task<IEnumerable<EmployeeModel>> SearchData(string name, int employeeID, string city, string country, int pageIndex, int pageSize);
        /// <summary>
        /// 更新員工資料
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Task<bool> UpdateEmpData(EmployeeModel model);
    }
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly DBList _DBList;
        public EmployeeRepository(IOptions<DBList> DBList)
        {
            _DBList = DBList.Value;
        }
        /// <summary>
        /// 取得Employee搜尋結果
        /// </summary>
        /// <param name="name"></param>
        /// <param name="employeeID"></param>
        /// <param name="city"></param>
        /// <param name="country"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<IEnumerable<EmployeeModel>> SearchData(string name, int employeeID, string city, string country, int pageIndex, int pageSize)
        {
            var sql = @"SELECT * FROM Employees WHERE 
            1=1
            ";
            var sqlParam = new DynamicParameters();
            if (!string.IsNullOrEmpty(name))
            {
                sqlParam.Add("@name", "%" + name + "%");
                sql += "AND FirstName+' '+LastName like @name ";
            }
            if (!string.IsNullOrEmpty(city))
            {
                sqlParam.Add("@city", city);
                sql += "AND City = @city ";
            }
            if (!string.IsNullOrEmpty(country))
            {
                sqlParam.Add("@country", country);
                sql += "AND Country = @country ";
            }
            if (employeeID > 0)
            {
                sqlParam.Add("@employeeID", employeeID);
                sql += "AND EmployeeID = @employeeID ";
            }
            sql += "ORDER BY EmployeeID";
            sql += $@" OFFSET {pageSize * (pageIndex - 1)} ROWS FETCH NEXT {pageSize} ROWS ONLY";
            try
            {
                using (var conn = new SqlConnection(_DBList.DefaultConnection))
                {
                    var result = await conn.QueryAsync<EmployeeModel>(sql, sqlParam);
                    return result;
                }
            }
            catch (Exception ex)
            {
                //TODO:於資料庫內記錄錯誤new Object {Message="取得Employee搜尋結果發生錯誤",ex}
                return null;
            }
        }
        /// <summary>
        /// 取得Employee搜尋結果總筆數
        /// </summary>
        /// <param name="name"></param>
        /// <param name="employeeID"></param>
        /// <param name="city"></param>
        /// <param name="country"></param>
        /// <returns></returns>
        public async Task<int> CountData(string name, int employeeID, string city, string country)
        {
            var sql = @"SELECT COUNT(EmployeeID) FROM Employees where 1=1 ";
            var sqlParam = new DynamicParameters();
            if (!string.IsNullOrEmpty(name))
            {
                sqlParam.Add("@name", "%" + name + "%");
                sql += "AND FirstName+LastName like @name ";
            }
            if (!string.IsNullOrEmpty(city))
            {
                sqlParam.Add("@city", city);
                sql += "AND City = @city ";
            }
            if (!string.IsNullOrEmpty(country))
            {
                sqlParam.Add("@country", country);
                sql += "AND Country = @country ";
            }
            if (employeeID > 0)
            {
                sqlParam.Add("@employeeID", employeeID);
                sql += "AND EmployeeID = @employeeID ";
            }

            try
            {
                using (var conn = new SqlConnection(_DBList.DefaultConnection))
                {
                    var result = await conn.QueryFirstOrDefaultAsync<int>(sql, sqlParam);
                    return result;
                }
            }
            catch (Exception ex)
            {
                //TODO:於資料庫內記錄錯誤new Object {Message="取得Employee資料總筆數發生錯誤",ex}
                return 0;
            }

        }
        /// <summary>
        /// 透過ID取得員工資料
        /// </summary>
        /// <param name="employeeId"></param>
        /// <returns></returns>
        public async Task<EmployeeModel> GetEmpDataById(int employeeId)
        {
            string sql = @"select * from Employees where eMPloyeeID=@empID";
            var sqlParam = new DynamicParameters();
            sqlParam.Add("@empID", employeeId);
            try
            {
                using (var conn = new SqlConnection(_DBList.DefaultConnection))
                {
                    var result = await conn.QueryFirstOrDefaultAsync<EmployeeModel>(sql, sqlParam);
                    return result;
                }
            }
            catch (Exception ex)
            {
                //TODO:於資料庫內記錄錯誤new Object {Message="透過ID取得員工資料發生錯誤",ex,employeeId}
                return new EmployeeModel();
            }
        }
        /// <summary>
        /// 更新員工資料
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<bool> UpdateEmpData(EmployeeModel model)
        {
            string sql = @"update Employees 
            set FirstName=@FirstName,
            LastName=@LastName,
            Title=@Title,
            City=@City,
            Country=@Country,
            HomePhone=@HomePhone,
            HireDate=@HireDate
            where EmployeeID=@EmployeeID";
            var sqlParam = new DynamicParameters();
            sqlParam.Add("@FirstName", model.FirstName);
            sqlParam.Add("@LastName", model.LastName);
            sqlParam.Add("@Title", model.Title);
            sqlParam.Add("@City", model.City);
            sqlParam.Add("@Country", model.Country);
            sqlParam.Add("@HomePhone", model.HomePhone);
            sqlParam.Add("@HireDate", model.HireDate);
            sqlParam.Add("@EmployeeID", model.EmployeeId);
            try
            {
                using (var conn = new SqlConnection(_DBList.DefaultConnection))
                {
                    var result = await conn.ExecuteAsync(sql, sqlParam);
                    return result > 0;
                }
            }
            catch (Exception ex)
            {
                //TODO:於資料庫內記錄錯誤new Object {Message="更新員工資料發生錯誤",ex,model}
                return false;
            }
        }
        /// <summary>
        /// 新增員工資料
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<bool> CreateEmpData(EmployeeModel model)
        {
            string sql = @"insert into Employees (FirstName,LastName,Title,City,Country,HomePhone,HireDate) values (@FirstName,@LastName,@Title,@City,@Country,@HomePhone,@HireDate)";
            var sqlParam = new DynamicParameters();
            sqlParam.Add("@FirstName", model.FirstName);
            sqlParam.Add("@LastName", model.LastName);
            sqlParam.Add("@Title", model.Title);
            sqlParam.Add("@City", model.City);
            sqlParam.Add("@Country", model.Country);
            sqlParam.Add("@HomePhone", model.HomePhone);
            sqlParam.Add("@HireDate", model.HireDate);
            try
            {
                using (var conn = new SqlConnection(_DBList.DefaultConnection))
                {
                    var result = await conn.ExecuteAsync(sql, sqlParam);
                    return result > 0;
                }
            }
            catch (Exception ex)
            {
                //TODO:於資料庫內記錄錯誤new Object {Message="新增員工資料發生錯誤",ex,model}
                return false;
            }
        }
        /// <summary>
        /// 刪除員工資料
        /// </summary>
        /// <param name="employeeId"></param>
        /// <returns></returns>
        public async Task<bool> DeleteEmpData(int employeeId)
        {
            string sql = @"delete from Employees where EmployeeID=@EmployeeID";
            var sqlParam = new DynamicParameters();
            sqlParam.Add("@EmployeeID", employeeId);
            try
            {
                using (var conn = new SqlConnection(_DBList.DefaultConnection))
                {
                    var result = await conn.ExecuteAsync(sql, sqlParam);
                    return result > 0;
                }
            }
            catch (Exception ex)
            {
                //TODO:於資料庫內記錄錯誤new Object {Message="刪除員工資料發生錯誤",ex,employeeId}
                return false;
            }
        }
    }
}
