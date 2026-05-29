using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace DataBase
{
    public class DataBase
    {
        private readonly string _connectionString;

        public DataBase(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Aquí puedes agregar métodos para interactuar con la base de datos
        public SqlConnection Connect()
        {
            var conn = new SqlConnection(_connectionString);
            conn.Open();
            return conn;
        }

        public IEnumerable<Entities.Personas> GetAll()
        {
            const string sqlBase = @"
                SELECT Id, Nombre, Edad, Sexo, CURP
                FROM   dbo.Personas
                ORDER  BY Id;";
            //WHERE  (@Nombre IS NULL OR Nombre LIKE '%' + @Nombre + '%')

            var lista = new List<Entities.Personas>();

            using (var conn = Connect())
            using (var cmd = new SqlCommand(sqlBase, conn))
            {
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Entities.Personas item = new Entities.Personas();
                        item.Id = reader.GetInt32(reader.GetOrdinal("Id"));
                        item.Nombre = reader.GetString(reader.GetOrdinal("Nombre"));
                        item.Edad = reader.GetInt32(reader.GetOrdinal("Edad"));
                        item.Sexo = reader.GetString(reader.GetOrdinal("Sexo"));
                        item.CURP = reader.GetString(reader.GetOrdinal("CURP"));
                        lista.Add(item);
                    }
                }
            }

            return lista;
        }

        public Entities.Personas GetByID(int id)
        {
            var lista = GetAll();
            return lista.FirstOrDefault(x => x.Id == id);
        }

        public Task<bool> Save(Entities.Personas persona)
        {
            int res = 0;
            using (var conn = Connect())
            {
                using (var cmd = new SqlCommand("INSERT INTO dbo.Personas (Nombre, Edad, Sexo, CURP) VALUES (@Nombre, @Edad, @Sexo, @CURP)", conn))
                {
                    cmd.Parameters.AddWithValue("@Nombre", persona.Nombre);
                    cmd.Parameters.AddWithValue("@Edad", persona.Edad);
                    cmd.Parameters.AddWithValue("@Sexo", persona.Sexo);
                    cmd.Parameters.AddWithValue("@CURP", persona.CURP);
                    res = cmd.ExecuteNonQuery();
                }
            }
            return Task.FromResult(res > 0);
        }

        public Task<bool> Update(Entities.Personas persona)
        {
            int res = 0;
            using (var conn = Connect())
            {
                using (var cmd = new SqlCommand("UPDATE dbo.Personas SET Nombre = @Nombre, Edad = @Edad, Sexo = @Sexo, CURP = @CURP WHERE Id = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", persona.Id);
                    cmd.Parameters.AddWithValue("@Nombre", persona.Nombre);
                    cmd.Parameters.AddWithValue("@Edad", persona.Edad);
                    cmd.Parameters.AddWithValue("@Sexo", persona.Sexo);
                    cmd.Parameters.AddWithValue("@CURP", persona.CURP);
                    res = cmd.ExecuteNonQuery();
                }
            }
            return Task.FromResult(res > 0);
        }

        public Task<bool> Delete(int id)
        {
            int res = 0;
            using (var conn = Connect())
            {
                using (var cmd = new SqlCommand("DELETE FROM dbo.Personas WHERE Id = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    res = cmd.ExecuteNonQuery();
                }
            }
            return Task.FromResult(res > 0);
        }
    }
}
