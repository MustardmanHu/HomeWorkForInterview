using Dapper;
using HomeworkForInterview.Repository.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace HomeworkForInterview.Repository.Repository
{
    public interface IEmployeeRepository
    {
        Task<int> CountData(string name, int employeeID, string city, string country);
        Task<IEnumerable<SearchEmployeeModel>> SearchData(string name, int employeeID, string city, string country, int pageIndex, int pageSize);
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
        public async Task<IEnumerable<SearchEmployeeModel>> SearchData(string name, int employeeID, string city, string country, int pageIndex, int pageSize)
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
                    var result = await conn.QueryAsync<SearchEmployeeModel>(sql, sqlParam);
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
    }
}
