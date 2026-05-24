using Npgsql;
using System;
using System.Collections.Generic;

namespace MyBibit.Models
{
    public class BibitContext
    {
        private string connectionString = "Host=localhost;Port=5432;Username=postgres;Password=Mandigo86;Database=db_bibit";

        //Read
        public List<Bibit> GetAll()
        {
            List<Bibit> list = new List<Bibit>();

            using (NpgsqlConnection conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM bibit";

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                using (NpgsqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Bibit b = new Bibit();
                        b.IdBibit = Convert.ToInt32(reader["id_bibit"]);
                        b.NamaBibit = reader["nama_bibit"].ToString() ?? "";
                        b.Jenis = reader["jenis"].ToString() ?? "";
                        b.Harga = Convert.ToInt32(reader["harga"]);
                        b.Stok = Convert.ToInt32(reader["stok"]);

                        list.Add(b);
                    }
                }
            }

            return list;
        }

        //Create
        public void Insert(Bibit b)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO bibit (nama_bibit, jenis, harga, stok) VALUES (@nama, @jenis, @harga, @stok)";

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nama", b.NamaBibit);
                    cmd.Parameters.AddWithValue("@jenis", b.Jenis);
                    cmd.Parameters.AddWithValue("@harga", b.Harga);
                    cmd.Parameters.AddWithValue("@stok", b.Stok);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        //Update
        public void Update(Bibit b)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE bibit SET nama_bibit=@nama, jenis=@jenis, harga=@harga, stok=@stok WHERE id_bibit=@id";

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", b.IdBibit);
                    cmd.Parameters.AddWithValue("@nama", b.NamaBibit);
                    cmd.Parameters.AddWithValue("@jenis", b.Jenis);
                    cmd.Parameters.AddWithValue("@harga", b.Harga);
                    cmd.Parameters.AddWithValue("@stok", b.Stok);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        //Delete
        public void Delete(int id)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM bibit WHERE id_bibit = @id";

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}