using LoginFormInMVC.IRepository;
using LoginFormInMVC.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace LoginFormInMVC.Repository
{
    public class Login : ILogin
    {
        private readonly string _Connstring;
        public Login(IConfiguration configuration)
        {
            _Connstring = configuration.GetConnectionString("DefaultConString");
        }
        public List<LoginModel> GetAll()
        {
            List<LoginModel>list= new List<LoginModel>();
            SqlConnection conn=new SqlConnection(_Connstring);
            using(SqlCommand cmd=new SqlCommand("select * from LoginData", conn))
            {
                conn.Open();
                SqlDataReader dr=cmd.ExecuteReader();
                while (dr.Read())
                {
                    LoginModel model = new LoginModel();
                   
                    model.Id = Convert.ToInt32(dr["userid"]);
                    //model.UserName = (string?)dr[1];
                    //model.Password = (string?)dr[2];
                    model.UserName = Convert.ToString(dr["usename"]);
                    model.Password = Convert.ToString(dr["password"]);
                    list.Add(model);
                }
            }
            return list;
        }

        public int Insert(LoginModel model)
        {
            int insert = 0;
            SqlConnection conn = new SqlConnection(_Connstring);
            using(SqlCommand cmd=new SqlCommand("usp_insertdata", conn))
            {
                cmd.CommandType=CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("username",model.UserName);
                cmd.Parameters.AddWithValue ("password",model.Password);
                conn.Open() ;
                insert = cmd.ExecuteNonQuery();
            }
            return insert;
        }
    }
}
