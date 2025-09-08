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
using System.Data.OleDb;
using System.Configuration;

namespace ECSWorkflow
{
    public partial class ECS_BulkUpload_CompletionDate : Form
    {
        public string connectionstringtxt = "Data Source=A20-CB-DBSE01P;Initial Catalog=DRD;User ID=DRDUsers;Password=24252425";
        //public string connectionstringtxt = ConfigurationManager.ConnectionStrings["KYC_RDC_Workflow.Properties.Settings.DRDConnectionString"].ConnectionString;
        //public string connectionstringtxt = System.Configuration.ConfigurationManager.ConnectionStrings["connection_string"].ConnectionString;
        SqlCommand cmd = new SqlCommand();
        SqlConnection conn = new SqlConnection();

        public ECS_BulkUpload_CompletionDate()
        {
            InitializeComponent();
        }

        private void ECS_BulkUpload_CompletionDate_Load(object sender, EventArgs e)
        {
            reset_overall();
        }

        public void reset_overall()
        {
            excelfilepath.Text = string.Empty;
            excelsheetname.Text = string.Empty;
            button3.Enabled = false;
            datagridview1_display_overall();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form4 obj_form4 = new Form4();
            obj_form4.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start("https://wtwonlineap.sharepoint.com/:x:/r/sites/tctnonclient_edskycoms/_layouts/15/Doc.aspx?sourcedoc=%7B6E11F3E4-63E9-45A5-A15A-A19DA5E7205B%7D&file=ECS_BulkUpload%20-%20CompletionDate.xls&action=default&mobileredirect=true");
            }
            catch (Exception ab)
            {
                MessageBox.Show("Unable to open link that was clicked. Following are the error generated details" + ab.ToString());
            }
        }

        public void datagridview1_display_overall()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            try
            {
                SqlDataAdapter sda = new SqlDataAdapter();
                DataTable dt = new DataTable();
                conn.ConnectionString = connectionstringtxt;
                cmd.Connection = conn;
                conn.Open();
                cmd.Parameters.Clear();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "select ID,Status,ECSApproverName,CompletionDate from dbo.tbl_ecsworkflow_ecs_completiondate_bulkupload_dotnet with(nolock)";
                sda.SelectCommand = cmd;
                sda.Fill(dt);
                dataGridView1.DataSource = dt;
                conn.Close();
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details : " + ab.ToString());
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(excelsheetname.Text))
            {
                MessageBox.Show("Please enter excel sheet name");
            }
            else
            {
                string messsage = "Do you want to upload these records?";
                string title = "Message Box";
                MessageBoxButtons buttons = MessageBoxButtons.YesNo;
                DialogResult result = MessageBox.Show(messsage, title, buttons);
                if (result == DialogResult.Yes)
                {
                    if (conn.State == ConnectionState.Open)
                    {
                        conn.Close();
                    }

                    try
                    {
                        button3.Enabled = true;
                        string pathconn = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + excelfilepath.Text + ";Extended Properties=\"Excel 8.0;HDR=Yes;\";";
                        OleDbConnection conne = new OleDbConnection(pathconn);
                        OleDbDataAdapter da = new OleDbDataAdapter("select * from [" + excelsheetname.Text + "$]", conne);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dataGridView1.DataSource = dt;
                    }
                    catch (Exception ab)
                    {
                        MessageBox.Show("Rows Uploaded Unsuccessfully");
                        MessageBox.Show("Error Generated Details :" + ab.ToString());
                    }
                }
                else
                {
                    excelfilepath.Focus();
                }
            }
        }

        private void reset_Click(object sender, EventArgs e)
        {
            reset_overall();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string messsage = "Do you want to upload these records in the final table?";
            string title = "Message Box";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(messsage, title, buttons);
            if (result == DialogResult.Yes)
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }

                try
                {
                    conn.ConnectionString = connectionstringtxt;
                    cmd.Connection = conn;
                    conn.Open();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "truncate table dbo.tbl_ecsworkflow_ecs_completiondate_bulkupload_dotnet";
                    cmd.ExecuteNonQuery();
                    conn.Close();

                    conn.ConnectionString = connectionstringtxt;
                    cmd.Connection = conn;
                    conn.Open();
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        //cmd.CommandText = "insert into dbo.tbl_ecsworkflow_project_completiondate_bulkupload_dotnet (ID,Status,ECSApproverName,CompletionDate,UploadDate,UploadedBy) values('" + row.Cells["txtID"].Value + "','" + row.Cells["txtStatus"].Value + "','" + row.Cells["txtECSApproverName"].Value + "','" + row.Cells["txtCompletionDate"].Value + "','" + DateTime.Now.ToLocalTime() + "','" + Environment.UserName.ToString() + "')";
                        cmd.CommandText = "insert into dbo.tbl_ecsworkflow_ecs_completiondate_bulkupload_dotnet (ID,Status,ECSApproverName,CompletionDate,UploadedBy) values('" + row.Cells["txtID"].Value + "','" + row.Cells["txtStatus"].Value + "','" + row.Cells["txtECSApproverName"].Value + "','" + row.Cells["txtCompletionDate"].Value + "','" + Environment.UserName.ToString() + "')";
                        cmd.ExecuteNonQuery();
                    }

                    conn.Close();


                    //updating records into final parties and inquiries table
                    int numrows = dataGridView1.Rows.Count - 1;
                    cmd.Parameters.Clear();
                    conn.ConnectionString = connectionstringtxt;
                    cmd.Connection = conn;

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "dbo.usp_ecsworkflow_ecs_completiondate_bulkupload_dotnet";
                    cmd.Parameters.AddWithValue("@UploadedBy", Environment.UserName.ToString());
                    cmd.Parameters.Add("@UploadErrorMessage", SqlDbType.NVarChar, 2000);
                    cmd.Parameters["@UploadErrorMessage"].Direction = ParameterDirection.Output;
                    conn.Open();
                    cmd.Connection = conn;
                    cmd.ExecuteNonQuery();

                    string uploadmessage = cmd.Parameters["@UploadErrorMessage"].Value.ToString();
                    MessageBox.Show("" + uploadmessage.ToString());
                    cmd.Parameters.Clear();
                    reset_overall();
                    conn.Close();

                    //MessageBox.Show("Rows uploaded successfully");
                }
                catch (Exception ab)
                {
                    MessageBox.Show("Rows uploaded unsuccessfully into final table");
                    if (conn.State == ConnectionState.Open)
                    {
                        conn.Close();
                    }
                    datagridview1_display_overall();
                    MessageBox.Show("Error Generated Details :" + ab.ToString());
                }
            }
            else
            {
                excelfilepath.Focus();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            if (openFileDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                this.excelfilepath.Text = openFileDialog1.FileName;
            }
        }
    }
}
