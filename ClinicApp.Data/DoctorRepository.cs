using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace ClinicApp.Data
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly string _connectionString;

        public DoctorRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<Doctor> GetAll()
        {
            var list = new List<Doctor>();

            const string sql =
                @"SELECT d.DoctorId, d.FullName, d.Fee, d.Experience, d.SpecialtyId, s.Name
                  FROM dbo.Doctors d
                  INNER JOIN dbo.Specialties s ON s.SpecialtyId = d.SpecialtyId
                  ORDER BY d.DoctorId";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Doctor
                        {
                            DoctorId = reader.GetInt32(0),
                            FullName = reader.GetString(1),
                            Fee = reader.GetDecimal(2),
                            Experience = reader.GetInt32(3),
                            SpecialtyId = reader.GetInt32(4),
                            SpecialtyName = reader.GetString(5)
                        });
                    }
                }
            }

            return list;
        }

        public void Add(Doctor p)
        {
            const string sql =
                @"INSERT INTO dbo.Doctors (FullName, Fee, Experience, SpecialtyId)
                  VALUES (@fullName, @fee, @experience, @specialtyId)";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@fullName", SqlDbType.NVarChar, 100).Value = p.FullName;
                var fee = cmd.Parameters.Add("@fee", SqlDbType.Decimal);
                fee.Precision = 10;
                fee.Scale = 2;
                fee.Value = p.Fee;
                cmd.Parameters.Add("@experience", SqlDbType.Int).Value = p.Experience;
                cmd.Parameters.Add("@specialtyId", SqlDbType.Int).Value = p.SpecialtyId;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Doctor p)
        {
            const string sql =
                @"UPDATE dbo.Doctors
                  SET FullName = @fullName, Fee = @fee, Experience = @experience
                  WHERE DoctorId = @id";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@fullName", SqlDbType.NVarChar, 100).Value = p.FullName;
                var fee = cmd.Parameters.Add("@fee", SqlDbType.Decimal);
                fee.Precision = 10;
                fee.Scale = 2;
                fee.Value = p.Fee;
                cmd.Parameters.Add("@experience", SqlDbType.Int).Value = p.Experience;
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = p.DoctorId;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            const string sql = "DELETE FROM dbo.Doctors WHERE DoctorId = @id";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Specialty> GetSpecialties()
        {
            var list = new List<Specialty>();
            const string sql = "SELECT SpecialtyId, Name FROM dbo.Specialties ORDER BY Name";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Specialty
                        {
                            SpecialtyId = reader.GetInt32(0),
                            Name = reader.GetString(1)
                        });
                    }
                }
            }

            return list;
        }
    }
}
