using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vulcanizing_Shop.RootFolder
{
    internal class DatabaseHelper
    {
        public static DataTable GetTable(string tableName, string orderBy)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(DbConfig.connectionString))
                {
                    conn.Open();

                    string query;

                    if (tableName == "Items")
                        query = $"SELECT Id, ItemName, Category, BrandName, Unit, UnitCost FROM {tableName} ORDER BY {orderBy}";
                    else
                        query = $"SELECT * FROM {tableName} ORDER BY {orderBy}";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (SqlException)
            {
                return new DataTable();
            }
        }

        public static DataTable SearchTable(string tableName, string idColumn, string keyword, string orderBy, params string[] searchColumns)
        {
            try
            {
                var connectionBuilder = new SqlConnectionStringBuilder(DbConfig.connectionString) { ConnectTimeout = 1 };
                using SqlConnection conn = new SqlConnection(connectionBuilder.ConnectionString);
                conn.Open();

                var predicates = new List<string> { $"CAST([{idColumn}] AS NVARCHAR(100)) LIKE @keyword" };
                predicates.AddRange(searchColumns.Select(column => $"[{column}] LIKE @keyword"));
                string query = $"SELECT * FROM [{tableName}] WHERE {string.Join(" OR ", predicates)} ORDER BY {orderBy}";

                using SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@keyword", $"%{keyword}%");
                using SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
            catch (SqlException)
            {
                return new DataTable();
            }
        }

        public static int? TryGetCount(string tableName)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(DbConfig.connectionString);
                conn.Open();
                using SqlCommand cmd = new SqlCommand($"SELECT COUNT(*) FROM [{tableName}]", conn);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (SqlException)
            {
                return null;
            }
        }



        public static DataRow GetRowById(string tableName, string idColumn, int id)
        {
            using (SqlConnection conn = new SqlConnection(DbConfig.connectionString))
            {
                conn.Open();
                string query = $"SELECT * FROM {tableName} WHERE {idColumn} = @Id";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@Id", id);

                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt.Rows.Count > 0 ? dt.Rows[0] : null;
            }
        }

        public static DataTable SearchItems(string keyword)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(DbConfig.connectionString))
                {
                    conn.Open();

                    string query = @"SELECT * FROM Items
                         WHERE CAST(Id AS NVARCHAR) LIKE @keyword 
                            OR ItemName LIKE @keyword";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (SqlException)
            {
                return new DataTable();
            }
        }

    }
}
