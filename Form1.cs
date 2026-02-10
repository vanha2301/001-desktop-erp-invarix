using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace PhanMemBaoBi
{
    public partial class INVARIX : Form
    {
        public INVARIX()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                string user = txtUser.Text.Trim();
                string pass = txtPass.Text; // thường không trim pass

                if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
                {
                    MessageBox.Show("Vui lòng nhập tài khoản và mật khẩu!");
                    return;
                }

                string connString = @"Data Source=localhost;Initial Catalog=erp_uc;Integrated Security=True;TrustServerCertificate=True";

                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();

                    string sql = @"
                                    SELECT TOP 1 *
                                    FROM dbo.[users]
                                    WHERE email = @user
                                      AND [password] = @pass
                                      AND is_active = 1;
                                ";


                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.CommandTimeout = 15;

                        cmd.Parameters.Add("@user", SqlDbType.VarChar, 120).Value = user;
                        cmd.Parameters.Add("@pass", SqlDbType.VarChar, 200).Value = pass;

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            if (dt.Rows.Count > 0)
                            {
                                // lấy user_id/full_name để truyền qua Dashboard:
                                // var row = dt.Rows[0];
                                // int userId = Convert.ToInt32(row["user_id"]);
                                // string fullName = row["full_name"].ToString();

                                FormDashboard f = new FormDashboard();
                                this.Hide();
                                f.ShowDialog();
                                this.Close();
                            }
                            else
                            {
                                MessageBox.Show("Tài khoản hoặc mật khẩu không chính xác!");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }

        }
    }
}
