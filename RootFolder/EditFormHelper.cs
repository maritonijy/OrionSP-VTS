using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vulcanizing_Shop.RootFolder
{

   
    internal class EditFormHelper
    {
        public static void AutoFillFields(
        TextBox idBox,
        string tableName,
        string idColumn,
        Dictionary<string, TextBox> columnMappings)
        {
            idBox.Leave += (s, e) =>
            {
                if (int.TryParse(idBox.Text.Trim(), out int id))
                {
                    DataRow row = DatabaseHelper.GetRowById(tableName, idColumn, id);
                    if (row != null)
                    {
                        foreach (var mapping in columnMappings)
                        {
                            string columnName = mapping.Key;
                            TextBox targetBox = mapping.Value;

                            if (row.Table.Columns.Contains(columnName))
                            {
                                object value = row[columnName];
                                targetBox.Text = value is decimal d ? d.ToString("0.00") : value.ToString();
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show($"{tableName} record not found.");
                    }
                }
            };
        }

        public static void AttachSave(
    Button saveButton,
    TextBox idBox,
    string tableName,
    string idColumn,
    Dictionary<string, TextBox> columnMappings)
        {
            saveButton.Click += (s, e) =>
            {
                if (!int.TryParse(idBox.Text.Trim(), out int id))
                {
                    MessageBox.Show("Invalid ID.");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(DbConfig.connectionString))
                {
                    conn.Open();

                    var setClauses = columnMappings.Keys.Select(c => $"{c} = @{c}");
                    string query = $"UPDATE {tableName} SET {string.Join(", ", setClauses)} WHERE {idColumn} = @Id";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        foreach (var mapping in columnMappings)
                        {
                            string columnName = mapping.Key;
                            string value = mapping.Value.Text.Trim();

                            // Whitespace check
                            if (string.IsNullOrWhiteSpace(value))
                            {
                                MessageBox.Show($"{columnName} cannot be empty or whitespace.");
                                return;
                            }

                            // UnitCost check
                            if (columnName == "UnitCost")
                            {
                                if (!decimal.TryParse(value, out decimal num))
                                {
                                    MessageBox.Show("Unit Cost must be a number.");
                                    return;
                                }
                                cmd.Parameters.AddWithValue($"@{columnName}", num);
                            }
                            else
                            {
                                cmd.Parameters.AddWithValue($"@{columnName}", value);
                            }
                        }

                        // Add @Id once
                        cmd.Parameters.AddWithValue("@Id", id);

                        int rows = cmd.ExecuteNonQuery();
                        MessageBox.Show(rows > 0 ? $"{tableName} updated successfully!" : $"No {tableName} record found.");

                        

                    }
                }
            };



        }

        public static void AttachDelete(
        Button DeleteButton,
        TextBox idBox,
        string tableName,
        string idColumn)
        {
            DeleteButton.Click += (s, e) =>
            {


                if (!int.TryParse(idBox.Text.Trim(), out int id))
                {
                    MessageBox.Show("Invalid ID.");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(DbConfig.connectionString))
                {
                    conn.Open();

                    string query = $"DELETE FROM {tableName} WHERE {idColumn} = @Id";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);

                        int rows = cmd.ExecuteNonQuery();
                        MessageBox.Show(rows > 0
                            ? $"{tableName} record deleted successfully!"
                            : $"No {tableName} record found.");
                    }
                }
            };
        }

    }


}

