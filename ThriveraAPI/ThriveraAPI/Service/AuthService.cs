using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Reflection;
using ThriveraAPI.Common;
using ThriveraAPI.Interface;
using ThriveraAPI.Models;

namespace ThriveraAPI.Service
{
    public class AuthService : IAuthHelper
    {
        private string EntrySource = "Web";
        private readonly CommonCls _con;
        public AuthService(CommonCls con)
        {
            _con = con;
        }
        public User.Details GetLogin(User.Login Model)
        {
            User.Details result = new User.Details();
            try
            {
                using (IDbConnection DBContext = new SqlConnection(_con.GetConnection()))
                {
                    int commandTimeout = 0;
                    var param = new DynamicParameters();
                    param.Add("@UserID", dbType: DbType.String, value: Model.UserName);
                    param.Add("@Password", dbType: DbType.String, value: _con.Encrypt(Model.Password));
                    param.Add("@SessionID", dbType: DbType.String, value: Model.SessionID ?? "");
                    param.Add("@IPAddress", dbType: DbType.String, value:Model.IPAddress ?? "");
                    param.Add("@LoginInfo", dbType: DbType.String, value: Model.LoginInfo ?? "");
                    param.Add("@EntrySource", dbType: DbType.String, value: EntrySource);
                    DBContext.Open();
                    using (var reader = DBContext.QueryMultiple("spu_GetLogin", param: param, commandType: CommandType.StoredProcedure, commandTimeout: commandTimeout))
                    {
                        result = reader.Read<User.Details>().FirstOrDefault();
                    }

                    DBContext.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }
    }
}
