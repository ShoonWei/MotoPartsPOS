using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;

namespace MotoPartsPOS
{
    public class DbHandler
    {
        //private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\MotoPartsDB.mdf;Integrated Security=True;Connect Timeout=30";
        private string connectionString;

        public DbHandler()
        {
            // 1. Windows က အပြည့်အဝ ရေးခွင့်ပေးထားတဲ့ AppData\Local ဖိုလ်ဒါလမ်းကြောင်း သတ်မှတ်မယ်
            string appDataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "TKS PearlTech", "Moto Parts POS");
            if (!Directory.Exists(appDataFolder))
            {
                Directory.CreateDirectory(appDataFolder);
            }

            string targetDbPath = Path.Combine(appDataFolder, "MotoPartsDB.mdf");

            // 2. အဲဒီထဲမှာ Database မရှိသေးရင် (ပထမဆုံး စဖွင့်ချိန်) Program Files ထဲက မူရင်းဖိုင်ကို ကူးထည့်ပေးမယ်
            if (!File.Exists(targetDbPath))
            {
                string sourceDbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "MotoPartsDB.mdf");
                if (File.Exists(sourceDbPath))
                {
                    File.Copy(sourceDbPath, targetDbPath);
                    File.SetAttributes(targetDbPath, FileAttributes.Normal); // Read-Only ဖြစ်နေရင် ပုံမှန်ပြန်ပြောင်းမယ်
                }
            }

            connectionString = $@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename={targetDbPath};Integrated Security=True;Connect Timeout=30";
        }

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

        //စုစုပေါင်း ရောင်းရငွေပမာဏကို ထုတ်ကြည့်ရန် 

        public decimal GetTotalAmount(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn)) 
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters); //parametersထဲကို ထည့်လိုက်တဲ့ value တွေအားလုံးကို addRange() methodကနေတစ်ဆင့် SqlCommand ဆီကိုပို့ပေး 
                    }

                    conn.Open();

                    //Database ကနေ ထုတ်လာပေးမဲ့ အဖြေကို object data type နဲ့ဖမ်း။
                    //ငွေကြေးက decimal data type ဖြစ်၍ decimal နဲ့ဖမ်းလို့ရသော်လည်း table ထဲတွင် ထုတ်ပြရန် data မရှိခဲ့လျှင် database သည် 0 ထုတ်မပေးဘဲ DBNull ကိုသာ ထုတ်ပေးတတ်၍ ဖြစ်သည်။
                    object result = cmd.ExecuteScalar();

                    //ExecuteScalar() Function is Sql Special method. table တစ်ခုလုံးကိုဆွဲထုတ်တာ မဟုတ်ဘဲ ပထမဆုံးသော row ၏ ပထမဆုံး cell ကို ဆွဲထုတ်ပေး 

                    return (result != null && result != DBNull.Value) ? Convert.ToDecimal(result) : 0;
                }
            }
        }

    }


}
