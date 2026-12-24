using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;

namespace MotoPartsPOS
{
    public class DbHandler
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLOCALDB;AttachDbFilename=D:\My Projects\MotoPartsPOS\MotoPartsPOS\MotoPartsDB.mdf;Integrated Security=True;Connect Timeout=30";
        
        // ၁။ Database ထဲသို့ ဒေတာ အသစ်ထည့်ရန် / ပြင်ရန် / ဖျက်ရန် (Insert, Update, Delete)

        public bool ExecuteQuery(string query, SqlParameter[] parameters=null)
        {
            using (SqlConnection conn= new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }

        // ၂။ Database ထဲက ဒေတာများကို ဇယား (DataTable) အဖြစ် ပြန်ဆွဲထုတ်ရန် (Select)
        public DataTable GetData(string query, SqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd= new SqlCommand(query, conn))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt); //database ထဲက အချက်အလက်တွေကို data table ထဲကို ဖြည့်လိုက်မယ် 
                    }
                }
            }
            return dt;
            //data table ကို form ဆီကိုပို့မယ် 
        }

    }


}
