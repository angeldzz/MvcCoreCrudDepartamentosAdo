using Microsoft.Data.SqlClient;
using MvcCoreCrudDepartamentosAdo.Models;

namespace MvcCoreCrudDepartamentosAdo.Repositories
{
    public class RepositoryDepartamentos
    {
        SqlConnection cn;
        SqlCommand com;
        SqlDataReader reader;
        public RepositoryDepartamentos()
        {
            string connectionstring = @"Data Source=""LOCALHOST \DEVELOPER"";Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=SA;Encrypt=True;Trust Server Certificate=True";
            this.cn = new SqlConnection(connectionstring);
            this.com = new SqlCommand();
            this.com.Connection = this.cn;
        }
        public async Task<List<Departamento>> GetDepartamentosAsync()
        {
            string sql = "SELECT DEPT_NO, DNOMBRE, LOC FROM DEPT";
            this.com.CommandType = System.Data.CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            List<Departamento> departamentos = new List<Departamento>();
            while (await this.reader.ReadAsync())
            {
                Departamento dept = new Departamento()
                {
                    DeptNo = (int)this.reader["DEPT_NO"],
                    Nombre = (string)this.reader["DNOMBRE"],
                    Localidad = (string)this.reader["LOC"]
                };
                departamentos.Add(dept);
            }
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
            return departamentos;
        }
        public async Task<Departamento> FindDepartamentoAsync(int id)
        {
            string sql = "SELECT DEPT_NO, DNOMBRE, LOC FROM DEPT WHERE DEPT_NO = @ID";
            this.com.CommandType = System.Data.CommandType.Text;
            this.com.CommandText = sql;
            this.com.Parameters.Clear();
            this.com.Parameters.AddWithValue("@ID", id);
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            Departamento dept = null;
            if (await this.reader.ReadAsync())
            {
                dept = new Departamento()
                {
                    DeptNo = (int)this.reader["DEPT_NO"],
                    Nombre = (string)this.reader["DNOMBRE"],
                    Localidad = (string)this.reader["LOC"]
                };
            }
            this.com.Parameters.Clear();
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
            return dept;
        }
        public async Task<int> CreateDepartamentoAsync(Departamento departamento)
        {
            string sql = "INSERT INTO DEPT (DEPT_NO, DNOMBRE, LOC) VALUES (@DEPT_NO, @DNOMBRE, @LOC)";
            this.com.CommandType = System.Data.CommandType.Text;
            this.com.CommandText = sql;
            this.com.Parameters.Clear();
            this.com.Parameters.AddWithValue("@DEPT_NO", departamento.DeptNo);
            this.com.Parameters.AddWithValue("@DNOMBRE", departamento.Nombre);
            this.com.Parameters.AddWithValue("@LOC", departamento.Localidad);
            await this.cn.OpenAsync();
            int registro = await this.com.ExecuteNonQueryAsync();
            this.com.Parameters.Clear();
            await this.cn.CloseAsync();
            return registro;
        }
        public async Task<int> UpdateDepartamentoAsync(Departamento departamento)
        {
            string sql = "UPDATE DEPT SET DNOMBRE=@DNOMBRE, LOC=@LOC WHERE DEPT_NO=@DEPT_NO";
            this.com.CommandType = System.Data.CommandType.Text;
            this.com.CommandText = sql;
            this.com.Parameters.Clear();
            this.com.Parameters.AddWithValue("@DEPT_NO", departamento.DeptNo);
            this.com.Parameters.AddWithValue("@DNOMBRE", departamento.Nombre);
            this.com.Parameters.AddWithValue("@LOC", departamento.Localidad);
            await this.cn.OpenAsync();
            int registro = await this.com.ExecuteNonQueryAsync();
            this.com.Parameters.Clear();
            await this.cn.CloseAsync();
            return registro;
        }
        public async Task<int> DeleteDepartamentoAsync(int id)
        {
            string sql = "DELETE FROM DEPT WHERE DEPT_NO=@DEPT_NO";
            this.com.CommandType = System.Data.CommandType.Text;
            this.com.CommandText = sql;
            this.com.Parameters.Clear();
            this.com.Parameters.AddWithValue("@DEPT_NO", id);
            await this.cn.OpenAsync();
            int registro = await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
            return registro;
        }
    }
}