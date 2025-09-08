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
    public partial class Form2 : Form
    {
        public string connectionstringtxt = "Data Source=A20-CB-DBSE01P;Initial Catalog=DRD;User ID=DRDUsers;Password=24252425";
        //public string connectionstringtxt = ConfigurationManager.ConnectionStrings["KYC_RDC_Workflow.Properties.Settings.DRDConnectionString"].ConnectionString;
        //string connectionstringtxt = System.Configuration.ConfigurationManager.ConnectionStrings["connection_string"].ConnectionString;
        SqlCommand cmd = new SqlCommand();
        SqlConnection conn = new SqlConnection();

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            attribute_list();
            requesttype_list();
            status_list();
            uibulkchange_list();
            //ecsadminteamemailaddress_list();
            reset_overall();
        }

        public void reset_overall()
        {
            id.Text = string.Empty;
            id.Enabled = false;
            requesttype.SelectedIndex = -1;
            requesteddateedtest.CustomFormat = " ";
            requestedtimeedtest.CustomFormat = " ";
            requesteddateist.CustomFormat = " ";
            requestedtimeist.CustomFormat = " ";
            requesteddateist.Enabled = false;
            requestedtimeist.Enabled = false;
            originalrequestoremailaddress.Text = string.Empty;
            ecsadminteamemailaddress.SelectedIndex = -1;
            ecsadminteamemailaddress.Enabled = false;
            cisid.Text = string.Empty;
            companyname.Text = string.Empty;
            cissupportrequestid.Text = string.Empty;
            attribute.SelectedIndex = -1;
            queryresolveddate.CustomFormat = " ";
            queryraisedtime.CustomFormat = " ";
            queryresolveddate.CustomFormat = " ";
            queryresolvedtime.CustomFormat = " ";
            approvalraiseddate.CustomFormat = " ";
            approvalraisedtime.CustomFormat = " ";
            approvalreceiveddate.CustomFormat = " ";
            approvalreceivedtime.CustomFormat = " ";
            status.SelectedIndex = -1;
            ecsapprovername.Text = string.Empty;
            ecsapprovername.Enabled = false;
            uibulkchange.SelectedIndex = -1;
            completiondate.CustomFormat = " ";
            completiontime.CustomFormat = " ";
            noofrequests.Value = 1;
            comments.Text = string.Empty;
            insert.Enabled = true;
            update.Enabled = false;
            todaysdate.Text = DateTime.Now.ToLongDateString();
            todaysdate.Visible = false;
            datagridview_display_overall();
        }

        private void reset_Click(object sender, EventArgs e)
        {
            reset_overall();
        }

        private void insert_Click(object sender, EventArgs e)
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            try
            {
                cmd.Parameters.Clear();
                conn.ConnectionString = connectionstringtxt;
                cmd.Connection = conn;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "dbo.usp_ecsworkflow_cis_insert_dotnet";
                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 1000);
                cmd.Parameters["@Message"].Direction = ParameterDirection.Output;
                //cmd.Parameters.AddWithValue("@SourceType", sourcetype.Text);
                cmd.Parameters.AddWithValue("@RequestType", requesttype.Text);
                cmd.Parameters.AddWithValue("@RequestedDateEDTEST", requesteddateedtest.Value.Date);
                cmd.Parameters.AddWithValue("@RequestedTimeEDTEST",requestedtimeedtest.Value.ToLongTimeString());
                //cmd.Parameters.AddWithValue("@RequestedDateIST", DBNull.Value);
                //cmd.Parameters.AddWithValue("@RequestedTimeIST", DBNull.Value);
                cmd.Parameters.AddWithValue("@OriginalRequestorEmailAddress", originalrequestoremailaddress.Text);
                if (string.IsNullOrEmpty(ecsadminteamemailaddress.Text))
                {
                    cmd.Parameters.AddWithValue("@ECSAdminTeamEmailAddress", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@ECSAdminTeamEmailAddress", ecsadminteamemailaddress.Text);
                }
                cmd.Parameters.AddWithValue("@CISID",cisid.Text);
                cmd.Parameters.AddWithValue("@CompanyName", companyname.Text);
                cmd.Parameters.AddWithValue("@CISSupportRequestID",cissupportrequestid.Text);
                cmd.Parameters.AddWithValue("@Attribute", attribute.Text);
                if (queryraiseddate.Text.Trim() == string.Empty)
                {
                    cmd.Parameters.AddWithValue("@QueryRaisedDate", DBNull.Value);
                    cmd.Parameters.AddWithValue("@QueryRaisedTime", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@QueryRaisedDate", queryraiseddate.Value.Date);
                    cmd.Parameters.AddWithValue("@QueryRaisedTime", queryraisedtime.Value.ToLongTimeString());
                }
                if (queryresolveddate.Text.Trim() == string.Empty)
                {
                    cmd.Parameters.AddWithValue("@QueryResolvedDate", DBNull.Value);
                    cmd.Parameters.AddWithValue("@QueryResolvedTime", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@QueryResolvedDate", queryresolveddate.Value.Date);
                    cmd.Parameters.AddWithValue("@QueryResolvedTime", queryresolvedtime.Value.ToLongTimeString());
                }
                if (approvalraiseddate.Text.Trim() == string.Empty)
                {
                    cmd.Parameters.AddWithValue("@ApprovalRaisedDate", DBNull.Value);
                    cmd.Parameters.AddWithValue("@ApprovalRaisedTime", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@ApprovalRaisedDate", approvalraiseddate.Value.Date);
                    cmd.Parameters.AddWithValue("@ApprovalRaisedTime", approvalraisedtime.Value.ToLongTimeString());
                }
                if (approvalreceiveddate.Text.Trim() == string.Empty)
                {
                    cmd.Parameters.AddWithValue("@ApprovalReceivedDate", DBNull.Value);
                    cmd.Parameters.AddWithValue("@ApprovalReceivedTime", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@ApprovalReceivedDate", approvalreceiveddate.Value.Date);
                    cmd.Parameters.AddWithValue("@ApprovalReceivedTime", approvalreceivedtime.Value.ToLongTimeString());
                }
                cmd.Parameters.AddWithValue("@Status", status.Text);
                cmd.Parameters.AddWithValue("@ECSApproverName", ecsapprovername.Text);
                cmd.Parameters.AddWithValue("@UIBulkChange", uibulkchange.Text);
                if (completiondate.Text.Trim() == string.Empty)
                {
                    cmd.Parameters.AddWithValue("@CompletionDate", DBNull.Value);
                    cmd.Parameters.AddWithValue("@CompletionTime", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@CompletionDate", completiondate.Value.Date);
                    cmd.Parameters.AddWithValue("@CompletionTime", completiontime.Value.ToLongTimeString());
                }
                cmd.Parameters.AddWithValue("@NoOfRequests", noofrequests.Value);
                if (string.IsNullOrEmpty(comments.Text))
                {
                    cmd.Parameters.AddWithValue("@Comments", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Comments", comments.Text);
                }
                cmd.Parameters.AddWithValue("@LastUpdatedBy", Environment.UserName.ToString());
                cmd.Parameters.AddWithValue("@LastUpdatedDateTime", DateTime.Now.ToLocalTime());
                cmd.Parameters.AddWithValue("@MachineName", Environment.MachineName.ToString());

                //If conditions
                //if (sourcetype.Text == string.Empty)
                //{
                //    MessageBox.Show("Please update Source Type");
                //}
                if (requesttype.Text == string.Empty)
                {
                    MessageBox.Show("Please update Request Type");
                }
                else if (requesteddateedtest.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Requested Date EDT EST");
                }
                else if (requestedtimeedtest.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Requested Time EDT EST");
                }
                else if (string.IsNullOrEmpty(originalrequestoremailaddress.Text))
                {
                    MessageBox.Show("Please update Original Requestor Email Address");
                }
                else if (string.IsNullOrEmpty(cisid.Text))
                {
                    MessageBox.Show("Please update CISID");
                }
                else if (string.IsNullOrEmpty(companyname.Text))
                {
                    MessageBox.Show("Please update Company Name");
                }
                else if (string.IsNullOrEmpty(cissupportrequestid.Text))
                {
                    MessageBox.Show("Please update CIS Support Request ID");
                }
                else if (string.IsNullOrEmpty(attribute.Text))
                {
                    MessageBox.Show("Please update Attribute name");
                }
                else if (string.IsNullOrEmpty(status.Text))
                {
                    MessageBox.Show("Please update Status");
                }
                else if (string.IsNullOrEmpty(uibulkchange.Text))
                {
                    MessageBox.Show("Please update [UI/Bulk Change]");
                }
                else if (noofrequests.Value < 1)
                {
                    MessageBox.Show("No of Requests cannot be less than 1");
                }
                else if (queryraiseddate.Text.Trim() != string.Empty && queryraisedtime.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Query Raised Time");
                }
                else if (queryraiseddate.Text.Trim() == string.Empty && queryraisedtime.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("Please update Query Raised Date");
                }
                else if (queryresolveddate.Text.Trim() != string.Empty && queryresolvedtime.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Query Resolved Time");
                }
                else if (queryresolveddate.Text.Trim() == string.Empty && queryresolvedtime.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("Please update Query Resolved Date");
                }
                else if (approvalraiseddate.Text.Trim() != string.Empty && approvalraisedtime.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Approval Raised Time");
                }
                else if (approvalraiseddate.Text.Trim() == string.Empty && approvalraisedtime.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("Please update Approval Raised Date");
                }
                else if (completiondate.Text.Trim() != string.Empty && completiontime.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Completion Date");
                }
                else if (completiondate.Text.Trim() == string.Empty && completiontime.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("Please update Completion Time");
                }
                else if (requesteddateedtest.Value.Date > todaysdate.Value.Date)
                {
                    MessageBox.Show("Requested Date cannot be more than Today's date");
                }
                else if (queryraiseddate.Text.Trim() != string.Empty && queryraiseddate.Value.Date > todaysdate.Value.Date)
                {
                    MessageBox.Show("Query Raised Date cannot be more than Today's date");
                }
                else if (queryresolveddate.Text.Trim() != string.Empty && queryresolveddate.Value.Date > todaysdate.Value.Date)
                {
                    MessageBox.Show("Query Resolved Date cannot be more than Today's date");
                }
                else if (approvalraiseddate.Text.Trim() != string.Empty && approvalraiseddate.Value.Date > todaysdate.Value.Date)
                {
                    MessageBox.Show("Approval Raised Date cannot be more than Today's date");
                }
                else if (approvalreceiveddate.Text.Trim() != string.Empty && approvalreceiveddate.Value.Date > todaysdate.Value.Date)
                {
                    MessageBox.Show("Approval Received Date cannot be more than Today's date");
                }
                else if (completiondate.Text.Trim() != string.Empty && completiondate.Value.Date > todaysdate.Value.Date)
                {
                    MessageBox.Show("Completion Date cannot be more than Today's Date");
                }
                else if (completiondate.Text.Trim() != string.Empty && requesteddateedtest.Value.Date > completiondate.Value.Date)
                {
                    MessageBox.Show("Requested Date cannot be more than Completion Date");
                }
                else if (queryraiseddate.Text.Trim() != string.Empty && requesteddateedtest.Value.Date > queryraiseddate.Value.Date)
                {
                    MessageBox.Show("Requested Date cannot be more than Query Raised Date");
                }
                else if (queryresolveddate.Text.Trim() != string.Empty && requesteddateedtest.Value.Date > queryresolveddate.Value.Date)
                {
                    MessageBox.Show("Requested Date cannot be more than Query Resolved Date");
                }
                else if (approvalraiseddate.Text.Trim() != string.Empty && requesteddateedtest.Value.Date > approvalraiseddate.Value.Date)
                {
                    MessageBox.Show("Requested Date cannot be more than Approval Raised Date");
                }
                else if (approvalreceiveddate.Text.Trim() != string.Empty && requesteddateedtest.Value.Date > approvalreceiveddate.Value.Date)
                {
                    MessageBox.Show("Requested Date cannot be more than Approval Received Date");
                }
                else if (queryraiseddate.Text.Trim() != string.Empty && queryresolveddate.Text.Trim() != string.Empty && queryraiseddate.Value.Date > queryresolveddate.Value.Date)
                {
                    MessageBox.Show("Query Raised Date cannot be more than Query Resolved Date");
                }
                else if (approvalraiseddate.Text.Trim() != string.Empty && approvalreceiveddate.Text.Trim() != string.Empty && approvalraiseddate.Value.Date > approvalreceiveddate.Value.Date)
                {
                    MessageBox.Show("Approval Raised Date cannot be more than Approval Received Date");
                }
                else if (queryraiseddate.Text.Trim() != string.Empty && completiondate.Value.Date < queryraiseddate.Value.Date)
                {
                    MessageBox.Show("Completion Date cannot be less than Query Raised Date");
                }
                else if (queryresolveddate.Text.Trim() != string.Empty && completiondate.Value.Date < queryresolveddate.Value.Date)
                {
                    MessageBox.Show("Completion Date cannot be less than Query Resolved Date");
                }
                else if (approvalraiseddate.Text.Trim() != string.Empty && completiondate.Value.Date < approvalraiseddate.Value.Date)
                {
                    MessageBox.Show("Completion Date cannot be less than Approval Raised Date");
                }
                else if (approvalreceiveddate.Text.Trim() != string.Empty && completiondate.Value.Date < approvalreceiveddate.Value.Date)
                {
                    MessageBox.Show("Completion Date cannot be less than Approval Received Date");
                }
                else if (approvalreceiveddate.Text.Trim() != string.Empty && status.Text == "Pending for Approval")
                {
                    MessageBox.Show("Since approval is received, status cannot be pending for approval");
                }
                else if (completiondate.Text.Trim() != string.Empty && status.Text != "Completed" && status.Text != "Cancelled")
                {
                    MessageBox.Show("As completion date is updated, status needs to be Completed or Cancelled");
                }
                else if (status.Text == "Completed" && completiondate.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Completion Date");
                }
                else if (status.Text == "Cancelled" && completiondate.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Completion Date");
                }
                else
                {
                    conn.Open();
                    cmd.Connection = conn;
                    cmd.ExecuteNonQuery();
                    string uploadmessage = cmd.Parameters["@Message"].Value.ToString();
                    MessageBox.Show("" + uploadmessage.ToString());
                    cmd.Parameters.Clear();
                    reset_overall();
                    conn.Close();
                }

            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details :" + ab.ToString());
            }
        }

        public void datagridview_display_overall()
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
                if (string.IsNullOrEmpty(searchbycisid.Text) && string.IsNullOrEmpty(searchbycissupportrequestid.Text) && string.IsNullOrEmpty(searchbycompanyname.Text))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "select top 10 ID,SourceType,RequestType,AssociateName,RequestedDateEDTEST,RequestedTimeEDTEST,RequestedDateIST,RequestedTimeIST,OriginalRequestorEmailAddress,ECSAdminTeamEmailAddress,CISID,CompanyName,CISSupportRequestID,Attribute,QueryRaisedDate,QueryRaisedTime,QueryResolvedDate,QueryResolvedTime,ApprovalRaisedDate,ApprovalRaisedTime,ApprovalReceivedDate,ApprovalReceivedTime,Status,ECSApproverName,UIBulkChange,CompletionDate,CompletionTime,NoOfRequests,Comments from dbo.tbl_ecsworkflow_cis_daily_dotnet with(nolock) where IsDeleted = 0 order by id asc";
                }
                else
                {

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "dbo.usp_ecsworkflow_cis_datagridview_dotnet";
                    if (string.IsNullOrEmpty(searchbycisid.Text))
                    {
                        cmd.Parameters.AddWithValue("@cisid", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@cisid", searchbycisid.Text);
                    }
                    if (string.IsNullOrEmpty(searchbycissupportrequestid.Text))
                    {
                        cmd.Parameters.AddWithValue("@cissupportrequestid", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@cissupportrequestid", searchbycissupportrequestid.Text);
                    }
                    if (string.IsNullOrEmpty(searchbycompanyname.Text))
                    {
                        cmd.Parameters.AddWithValue("@companyname", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@companyname", searchbycompanyname.Text);
                    }

                }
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

        private void requesteddateedtest_ValueChanged(object sender, EventArgs e)
        {
            requesteddateedtest.CustomFormat = "dd-MMMM-yyyy";
        }

        private void requesteddateedtest_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                requesteddateedtest.CustomFormat = " ";
            }
        }

        private void requestedtimeedtest_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                requestedtimeedtest.CustomFormat = " ";
            }
        }

        private void requestedtimeedtest_MouseDown(object sender, MouseEventArgs e)
        {
            requestedtimeedtest.CustomFormat = "HH:mm:ss";
            requestedtimeedtest.Text = DateTime.Now.ToLongTimeString();
        }

        private void queryraiseddate_ValueChanged(object sender, EventArgs e)
        {
            queryraiseddate.CustomFormat = "dd-MMMM-yyyy";
        }

        private void queryraiseddate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                queryraiseddate.CustomFormat = " ";
            }
        }

        private void queryraisedtime_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                queryraisedtime.CustomFormat = " ";
            }
        }

        private void queryraisedtime_MouseDown(object sender, MouseEventArgs e)
        {
            queryraisedtime.CustomFormat = "HH:mm:ss";
            queryraisedtime.Text = DateTime.Now.ToLongTimeString();
        }

        private void queryresolveddate_ValueChanged(object sender, EventArgs e)
        {
            queryresolveddate.CustomFormat = "dd-MMMM-yyyy";
        }

        private void queryresolveddate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                queryresolveddate.CustomFormat = " ";
            }
        }

        private void queryresolvedtime_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                queryresolvedtime.CustomFormat = " ";
            }
        }

        private void queryresolvedtime_MouseDown(object sender, MouseEventArgs e)
        {
            queryresolvedtime.CustomFormat = "HH:mm:ss";
            queryresolvedtime.Text = DateTime.Now.ToLongTimeString();
        }

        private void approvalraiseddate_ValueChanged(object sender, EventArgs e)
        {
            approvalraiseddate.CustomFormat = "dd-MMMM-yyyy";
        }

        private void approvalraiseddate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                approvalraiseddate.CustomFormat = " ";
            }
        }

        private void approvalraisedtime_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                approvalraisedtime.CustomFormat = " ";
            }
        }

        private void approvalraisedtime_MouseDown(object sender, MouseEventArgs e)
        {
            approvalraisedtime.CustomFormat = "HH:mm:ss";
            approvalraisedtime.Text = DateTime.Now.ToLongTimeString();
        }

        private void approvalreceiveddate_ValueChanged(object sender, EventArgs e)
        {
            approvalreceiveddate.CustomFormat = "dd-MMMM-yyyy";
        }

        private void approvalreceiveddate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                approvalreceiveddate.CustomFormat = " ";
            }
        }

        private void approvalreceivedtime_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                approvalreceivedtime.CustomFormat = " ";
            }
        }

        private void approvalreceivedtime_MouseDown(object sender, MouseEventArgs e)
        {
            approvalreceivedtime.CustomFormat = "HH:mm:ss";
            approvalreceivedtime.Text = DateTime.Now.ToLongTimeString();
        }

        private void completiondate_ValueChanged(object sender, EventArgs e)
        {
            completiondate.CustomFormat = "dd-MMMM-yyyy";
        }

        private void completiondate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                completiondate.CustomFormat = " ";
            }
        }

        private void completiontime_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                completiontime.CustomFormat = " ";
            }
        }

        private void completiontime_MouseDown(object sender, MouseEventArgs e)
        {
            completiontime.CustomFormat = "HH:mm:ss";
            completiontime.Text = DateTime.Now.ToLongTimeString();
        }

        public void ecsadminteamemailaddress_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            try
            {
                EcsAdminTeamEmailAddress obj_emailaddress = new EcsAdminTeamEmailAddress();
                DataTable dtaa = new DataTable();
                obj_emailaddress.emailaddress_list(dtaa);
                ecsadminteamemailaddress.DataSource = dtaa;
                ecsadminteamemailaddress.DisplayMember = "ecsadminteamemailaddress";
                conn.Close();
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details :" + ab.ToString());
            }
        }
        
        public void attribute_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            try
            {
                Attribute obj_attribute = new Attribute();
                DataTable dtaa = new DataTable();
                obj_attribute.attribute_cis_list(dtaa);
                attribute.DataSource = dtaa;
                attribute.DisplayMember = "Attribute";
                conn.Close();
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details :" + ab.ToString());
            }
        }

        

        public void requesttype_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            try
            {
                RequestType obj_requesttype = new RequestType();
                DataTable dtaa = new DataTable();
                obj_requesttype.requesttype_cis_list(dtaa);
                requesttype.DataSource = dtaa;
                requesttype.DisplayMember = "RequestType";
                conn.Close();
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details :" + ab.ToString());
            }
        }

        public void status_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            try
            {
                Status obj_status = new Status();
                DataTable dtaa = new DataTable();
                obj_status.status_cis_list(dtaa);
                status.DataSource = dtaa;
                status.DisplayMember = "Status";
                conn.Close();
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details :" + ab.ToString());
            }
        }

        public void uibulkchange_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            try
            {
                UIBulkChange obj_uibulkchange = new UIBulkChange();
                DataTable dtaa = new DataTable();
                obj_uibulkchange.uibulkchange_list(dtaa);
                uibulkchange.DataSource = dtaa;
                uibulkchange.DisplayMember = "UIBulkChange";
                conn.Close();
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details :" + ab.ToString());
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start("http://A20-CB-DBSE01P/Reports/report/DRD%20MI%20Mumbai/DRD%20Reports/rpt_SSRS_ECSWorkflow_CIS_RawData_DotNet");
            }
            catch (Exception ab)
            {
                MessageBox.Show("Unable to open link that was clicked. Following are the error generated details" + ab.ToString());
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string messsage = "Do you want to update the record?";
            string title = "Message Box";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(messsage, title, buttons);
            if (result == DialogResult.Yes)
                //try
                //{
                    {
                        if (e.RowIndex >= 0)
                        {
                            DataGridViewRow row = this.dataGridView1.Rows[e.RowIndex];
                            id.Text = row.Cells["txtID"].Value.ToString();
                            requesttype.Text = row.Cells["txtRequestType"].Value.ToString();
                            requesteddateedtest.Text = row.Cells["txtRequestedDateEDTEST"].Value.ToString();
                            requesteddateedtest.CustomFormat = "dd-MMMM-yyyy";
                            requestedtimeedtest.Text = row.Cells["txtRequestedTimeEDTEST"].Value.ToString();
                            requestedtimeedtest.CustomFormat = "HH:mm:ss";
                            requesteddateist.Text = row.Cells["txtRequestedDateIST"].Value.ToString();
                            requesteddateist.CustomFormat = "dd-MMMM-yyyy";
                            requestedtimeist.Text = row.Cells["txtRequestedTimeIST"].Value.ToString();
                            requestedtimeist.CustomFormat = "HH:mm:ss";
                            originalrequestoremailaddress.Text = row.Cells["txtOriginalRequestorEmailAddress"].Value.ToString();
                            if (string.IsNullOrEmpty(row.Cells["txtECSAdminTeamEmailAddress"].Value.ToString()))
                            {
                                ecsadminteamemailaddress.SelectedIndex = -1;
                            }
                            else
                            {
                                ecsadminteamemailaddress.Text = row.Cells["txtECSAdminTeamEmailAddress"].Value.ToString();
                            }
                            cisid.Text = row.Cells["txtCISID"].Value.ToString();
                            companyname.Text = row.Cells["txtCompanyName"].Value.ToString();
                            cissupportrequestid.Text = row.Cells["txtCISSupportRequestID"].Value.ToString();
                            attribute.Text = row.Cells["txtAttribute"].Value.ToString();
                            if (string.IsNullOrEmpty(row.Cells["txtQueryRaisedDate"].Value.ToString()))
                            {
                                queryraiseddate.CustomFormat = " ";
                                queryraisedtime.CustomFormat = " ";
                            }
                            else
                            {
                                queryraiseddate.Text = row.Cells["txtQueryRaisedDate"].Value.ToString();
                                queryraiseddate.CustomFormat = "dd-MMMM-yyyy";
                                queryraisedtime.Text = row.Cells["txtQueryRaisedTime"].Value.ToString();
                                queryraisedtime.CustomFormat = "HH:mm:ss";
                            }
                            if (string.IsNullOrEmpty(row.Cells["txtQueryResolvedDate"].Value.ToString()))
                            {
                                queryresolveddate.CustomFormat = " ";
                                queryresolvedtime.CustomFormat = " ";
                            }
                            else
                            {
                                queryresolveddate.Text = row.Cells["txtQueryResolvedDate"].Value.ToString();
                                queryresolveddate.CustomFormat = "dd-MMMM-yyyy";
                                queryresolvedtime.Text = row.Cells["txtQueryResolvedTime"].Value.ToString();
                                queryresolvedtime.CustomFormat = "HH:mm:ss";
                            }
                            if (string.IsNullOrEmpty(row.Cells["txtApprovalRaisedDate"].Value.ToString()))
                            {
                                approvalraiseddate.CustomFormat = " ";
                                approvalraisedtime.CustomFormat = " ";
                            }
                            else
                            {
                                approvalraiseddate.Text = row.Cells["txtApprovalRaisedDate"].Value.ToString();
                                approvalraiseddate.CustomFormat = "dd-MMMM-yyyy";
                                approvalraisedtime.Text = row.Cells["txtApprovalRaisedTime"].Value.ToString();
                                approvalraisedtime.CustomFormat = "HH:mm:ss";
                            }
                            if (string.IsNullOrEmpty(row.Cells["txtApprovalReceivedDate"].Value.ToString()))
                            {
                                approvalreceiveddate.CustomFormat = " ";
                                approvalreceivedtime.CustomFormat = " ";
                            }
                            else
                            {
                                approvalreceiveddate.Text = row.Cells["txtApprovalReceivedDate"].Value.ToString();
                                approvalreceiveddate.CustomFormat = "dd-MMMM-yyyy";
                                approvalreceivedtime.Text = row.Cells["txtApprovalReceivedTime"].Value.ToString();
                                approvalreceivedtime.CustomFormat = "HH:mm:ss";
                            }
                            status.Text = row.Cells["txtStatus"].Value.ToString();
                            if (string.IsNullOrEmpty(row.Cells["txtECSApproverName"].Value.ToString()))
                            {
                                ecsapprovername.Text = string.Empty;
                            }
                            else
                            {
                                ecsapprovername.Text = row.Cells["txtECSApproverName"].Value.ToString();
                            }
                            uibulkchange.Text = row.Cells["txtUIBulkChange"].Value.ToString();
                            if (string.IsNullOrEmpty(row.Cells["txtCompletionDate"].Value.ToString()))
                            {
                                completiondate.CustomFormat = " ";
                                completiontime.CustomFormat = " ";
                            }
                            else
                            {
                                completiondate.Text = row.Cells["txtCompletionDate"].Value.ToString();
                                completiondate.CustomFormat = "dd-MMMM-yyyy";
                                completiontime.Text = row.Cells["txtCompletionTime"].Value.ToString();
                                completiontime.CustomFormat = "HH:mm:ss";
                            }
                            noofrequests.Value = Convert.ToInt32(row.Cells["txtNoOfRequests"].Value);
                            if (string.IsNullOrEmpty(row.Cells["txtComments"].Value.ToString()))
                            {
                                comments.Text = string.Empty;
                            }
                            else
                            {
                                comments.Text = row.Cells["txtComments"].Value.ToString();
                            }
                        }
                        update.Enabled = true;
                        insert.Enabled = false;
                    }
                //}
                //catch (Exception ab)
                //{
                  //  MessageBox.Show("Please click on ok and continue updating the record :" + ab.ToString());
                    //update.Enabled = true;
                    //insert.Enabled = false;
                //}
            else
            {
                id.Focus();
                update.Enabled = false;
                insert.Enabled = true;
            }
        }

        private void requesteddateedtest_MouseHover(object sender, EventArgs e)
        {
            requesteddateedtest.CustomFormat = "dd-MMMM-yyyy";
        }

        private void requestedtimeedtest_MouseHover(object sender, EventArgs e)
        {
            //requestedtimeedtest.CustomFormat = "HH:mm:ss";
            //requestedtimeedtest.Text = DateTime.Now.ToLongTimeString();
        }

        private void completiondate_MouseHover(object sender, EventArgs e)
        {
            completiondate.CustomFormat = "dd-MMMM-yyyy";
        }

        private void completiontime_MouseHover(object sender, EventArgs e)
        {
            //completiontime.CustomFormat = "HH:mm:ss";
            //completiontime.Text = DateTime.Now.ToLongTimeString();
        }

        private void searchbycissupportrequestid_TextChanged(object sender, EventArgs e)
        {
            datagridview_display_overall();
        }

        private void searchbycisid_TextAlignChanged(object sender, EventArgs e)
        {

        }

        private void searchbycisid_TextChanged(object sender, EventArgs e)
        {
            datagridview_display_overall();
        }

        private void searchbycompanyname_TextChanged(object sender, EventArgs e)
        {
            datagridview_display_overall();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form4 obj_form4 = new Form4();
            obj_form4.Show();
        }

        private void update_Click(object sender, EventArgs e)
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            try
            {
                cmd.Parameters.Clear();
                conn.ConnectionString = connectionstringtxt;
                cmd.Connection = conn;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "dbo.usp_ecsworkflow_cis_update_dotnet";
                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 1000);
                cmd.Parameters["@Message"].Direction = ParameterDirection.Output;
                //cmd.Parameters.AddWithValue("@SourceType", sourcetype.Text);
                cmd.Parameters.AddWithValue("@ID",id.Text);
                cmd.Parameters.AddWithValue("@RequestType", requesttype.Text);
                cmd.Parameters.AddWithValue("@RequestedDateEDTEST", requesteddateedtest.Value.Date);
                cmd.Parameters.AddWithValue("@RequestedTimeEDTEST", requestedtimeedtest.Value.ToLongTimeString());
                //cmd.Parameters.AddWithValue("@RequestedDateIST", DBNull.Value);
                //cmd.Parameters.AddWithValue("@RequestedTimeIST", DBNull.Value);
                cmd.Parameters.AddWithValue("@OriginalRequestorEmailAddress", originalrequestoremailaddress.Text);
                if (string.IsNullOrEmpty(ecsadminteamemailaddress.Text))
                {
                    cmd.Parameters.AddWithValue("@ECSAdminTeamEmailAddress", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@ECSAdminTeamEmailAddress", ecsadminteamemailaddress.Text);
                }
                cmd.Parameters.AddWithValue("@CISID", cisid.Text);
                cmd.Parameters.AddWithValue("@CompanyName", companyname.Text);
                cmd.Parameters.AddWithValue("@CISSupportRequestID", cissupportrequestid.Text);
                cmd.Parameters.AddWithValue("@Attribute", attribute.Text);
                if (queryraiseddate.Text.Trim() == string.Empty)
                {
                    cmd.Parameters.AddWithValue("@QueryRaisedDate", DBNull.Value);
                    cmd.Parameters.AddWithValue("@QueryRaisedTime", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@QueryRaisedDate", queryraiseddate.Value.Date);
                    cmd.Parameters.AddWithValue("@QueryRaisedTime", queryraisedtime.Value.ToLongTimeString());
                }
                if (queryresolveddate.Text.Trim() == string.Empty)
                {
                    cmd.Parameters.AddWithValue("@QueryResolvedDate", DBNull.Value);
                    cmd.Parameters.AddWithValue("@QueryResolvedTime", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@QueryResolvedDate", queryresolveddate.Value.Date);
                    cmd.Parameters.AddWithValue("@QueryResolvedTime", queryresolvedtime.Value.ToLongTimeString());
                }
                if (approvalraiseddate.Text.Trim() == string.Empty)
                {
                    cmd.Parameters.AddWithValue("@ApprovalRaisedDate", DBNull.Value);
                    cmd.Parameters.AddWithValue("@ApprovalRaisedTime", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@ApprovalRaisedDate", approvalraiseddate.Value.Date);
                    cmd.Parameters.AddWithValue("@ApprovalRaisedTime", approvalraisedtime.Value.ToLongTimeString());
                }
                if (approvalreceiveddate.Text.Trim() == string.Empty)
                {
                    cmd.Parameters.AddWithValue("@ApprovalReceivedDate", DBNull.Value);
                    cmd.Parameters.AddWithValue("@ApprovalReceivedTime", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@ApprovalReceivedDate", approvalreceiveddate.Value.Date);
                    cmd.Parameters.AddWithValue("@ApprovalReceivedTime", approvalreceivedtime.Value.ToLongTimeString());
                }
                cmd.Parameters.AddWithValue("@Status", status.Text);
                cmd.Parameters.AddWithValue("@ECSApproverName", ecsapprovername.Text);
                cmd.Parameters.AddWithValue("@UIBulkChange", uibulkchange.Text);
                if (completiondate.Text.Trim() == string.Empty)
                {
                    cmd.Parameters.AddWithValue("@CompletionDate", DBNull.Value);
                    cmd.Parameters.AddWithValue("@CompletionTime", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@CompletionDate", completiondate.Value.Date);
                    cmd.Parameters.AddWithValue("@CompletionTime", completiontime.Value.ToLongTimeString());
                }
                cmd.Parameters.AddWithValue("@NoOfRequests", noofrequests.Value);
                if (string.IsNullOrEmpty(comments.Text))
                {
                    cmd.Parameters.AddWithValue("@Comments", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Comments", comments.Text);
                }
                cmd.Parameters.AddWithValue("@LastUpdatedBy", Environment.UserName.ToString());
                cmd.Parameters.AddWithValue("@LastUpdatedDateTime", DateTime.Now.ToLocalTime());
                cmd.Parameters.AddWithValue("@MachineName", Environment.MachineName.ToString());

                //If conditions
                //if (sourcetype.Text == string.Empty)
                //{
                //    MessageBox.Show("Please update Source Type");
                //}
                if (requesttype.Text == string.Empty)
                {
                    MessageBox.Show("Please update Request Type");
                }
                else if (requesteddateedtest.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Requested Date EDT EST");
                }
                else if (requestedtimeedtest.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Requested Time EDT EST");
                }
                else if (string.IsNullOrEmpty(originalrequestoremailaddress.Text))
                {
                    MessageBox.Show("Please update Original Requestor Email Address");
                }
                else if (string.IsNullOrEmpty(cisid.Text))
                {
                    MessageBox.Show("Please update CISID");
                }
                else if (string.IsNullOrEmpty(companyname.Text))
                {
                    MessageBox.Show("Please update Company Name");
                }
                else if (string.IsNullOrEmpty(cissupportrequestid.Text))
                {
                    MessageBox.Show("Please update CIS Support Request ID");
                }
                else if (string.IsNullOrEmpty(attribute.Text))
                {
                    MessageBox.Show("Please update Attribute name");
                }
                else if (string.IsNullOrEmpty(status.Text))
                {
                    MessageBox.Show("Please update Status");
                }
                else if (string.IsNullOrEmpty(uibulkchange.Text))
                {
                    MessageBox.Show("Please update [UI/Bulk Change]");
                }
                else if (noofrequests.Value < 1)
                {
                    MessageBox.Show("No of Requests cannot be less than 1");
                }
                else if (queryraiseddate.Text.Trim() != string.Empty && queryraisedtime.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Query Raised Time");
                }
                else if (queryraiseddate.Text.Trim() == string.Empty && queryraisedtime.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("Please update Query Raised Date");
                }
                else if (queryresolveddate.Text.Trim() != string.Empty && queryresolvedtime.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Query Resolved Time");
                }
                else if (queryresolveddate.Text.Trim() == string.Empty && queryresolvedtime.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("Please update Query Resolved Date");
                }
                else if (approvalraiseddate.Text.Trim() != string.Empty && approvalraisedtime.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Approval Raised Time");
                }
                else if (approvalraiseddate.Text.Trim() == string.Empty && approvalraisedtime.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("Please update Approval Raised Date");
                }
                else if (completiondate.Text.Trim() != string.Empty && completiontime.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Completion Date");
                }
                else if (completiondate.Text.Trim() == string.Empty && completiontime.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("Please update Completion Time");
                }
                else if (requesteddateedtest.Value.Date > todaysdate.Value.Date)
                {
                    MessageBox.Show("Requested Date cannot be more than Today's date");
                }
                else if (queryraiseddate.Text.Trim() != string.Empty && queryraiseddate.Value.Date > todaysdate.Value.Date)
                {
                    MessageBox.Show("Query Raised Date cannot be more than Today's date");
                }
                else if (queryresolveddate.Text.Trim() != string.Empty && queryresolveddate.Value.Date > todaysdate.Value.Date)
                {
                    MessageBox.Show("Query Resolved Date cannot be more than Today's date");
                }
                else if (approvalraiseddate.Text.Trim() != string.Empty && approvalraiseddate.Value.Date > todaysdate.Value.Date)
                {
                    MessageBox.Show("Approval Raised Date cannot be more than Today's date");
                }
                else if (approvalreceiveddate.Text.Trim() != string.Empty && approvalreceiveddate.Value.Date > todaysdate.Value.Date)
                {
                    MessageBox.Show("Approval Received Date cannot be more than Today's date");
                }
                else if (completiondate.Text.Trim() != string.Empty && completiondate.Value.Date > todaysdate.Value.Date)
                {
                    MessageBox.Show("Completion Date cannot be more than Today's Date");
                }
                else if (completiondate.Text.Trim() != string.Empty && requesteddateedtest.Value.Date > completiondate.Value.Date)
                {
                    MessageBox.Show("Requested Date cannot be more than Completion Date");
                }
                else if (queryraiseddate.Text.Trim() != string.Empty && requesteddateedtest.Value.Date > queryraiseddate.Value.Date)
                {
                    MessageBox.Show("Requested Date cannot be more than Query Raised Date");
                }
                else if (queryresolveddate.Text.Trim() != string.Empty && requesteddateedtest.Value.Date > queryresolveddate.Value.Date)
                {
                    MessageBox.Show("Requested Date cannot be more than Query Resolved Date");
                }
                else if (approvalraiseddate.Text.Trim() != string.Empty && requesteddateedtest.Value.Date > approvalraiseddate.Value.Date)
                {
                    MessageBox.Show("Requested Date cannot be more than Approval Raised Date");
                }
                else if (approvalreceiveddate.Text.Trim() != string.Empty && requesteddateedtest.Value.Date > approvalreceiveddate.Value.Date)
                {
                    MessageBox.Show("Requested Date cannot be more than Approval Received Date");
                }
                else if (queryraiseddate.Text.Trim() != string.Empty && queryresolveddate.Text.Trim() != string.Empty && queryraiseddate.Value.Date > queryresolveddate.Value.Date)
                {
                    MessageBox.Show("Query Raised Date cannot be more than Query Resolved Date");
                }
                else if (approvalraiseddate.Text.Trim() != string.Empty && approvalreceiveddate.Text.Trim() != string.Empty && approvalraiseddate.Value.Date > approvalreceiveddate.Value.Date)
                {
                    MessageBox.Show("Approval Raised Date cannot be more than Approval Received Date");
                }
                else if (queryraiseddate.Text.Trim() != string.Empty && completiondate.Value.Date < queryraiseddate.Value.Date)
                {
                    MessageBox.Show("Completion Date cannot be less than Query Raised Date");
                }
                else if (queryresolveddate.Text.Trim() != string.Empty && completiondate.Value.Date < queryresolveddate.Value.Date)
                {
                    MessageBox.Show("Completion Date cannot be less than Query Resolved Date");
                }
                else if (approvalraiseddate.Text.Trim() != string.Empty && completiondate.Value.Date < approvalraiseddate.Value.Date)
                {
                    MessageBox.Show("Completion Date cannot be less than Approval Raised Date");
                }
                else if (approvalreceiveddate.Text.Trim() != string.Empty && completiondate.Value.Date < approvalreceiveddate.Value.Date)
                {
                    MessageBox.Show("Completion Date cannot be less than Approval Received Date");
                }
                else if (approvalreceiveddate.Text.Trim() != string.Empty && status.Text == "Pending for Approval")
                {
                    MessageBox.Show("Since approval is received, status cannot be pending for approval");
                }
                else if (completiondate.Text.Trim() != string.Empty && status.Text != "Completed" && status.Text != "Cancelled")
                {
                    MessageBox.Show("As completion date is updated, status needs to be Completed or Cancelled");
                }
                else if (status.Text == "Completed" && completiondate.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Completion Date");
                }
                else if (status.Text == "Cancelled" && completiondate.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Completion Date");
                }
                else
                {
                    conn.Open();
                    cmd.Connection = conn;
                    cmd.ExecuteNonQuery();
                    string uploadmessage = cmd.Parameters["@Message"].Value.ToString();
                    MessageBox.Show("" + uploadmessage.ToString());
                    cmd.Parameters.Clear();
                    reset_overall();
                    conn.Close();
                }

            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details :" + ab.ToString());
            }
        }

        
    }
}
