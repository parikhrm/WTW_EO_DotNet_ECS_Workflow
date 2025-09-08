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
    public partial class Form3 : Form
    {
        public string connectionstringtxt = "Data Source=A20-CB-DBSE01P;Initial Catalog=DRD;User ID=DRDUsers;Password=24252425";
        //public string connectionstringtxt = ConfigurationManager.ConnectionStrings["KYC_RDC_Workflow.Properties.Settings.DRDConnectionString"].ConnectionString;
        //string connectionstringtxt = System.Configuration.ConfigurationManager.ConnectionStrings["connection_string"].ConnectionString;
        SqlCommand cmd = new SqlCommand();
        SqlConnection conn = new SqlConnection();

        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            projecttype_list();
            attribute_list();
            status_list();
            uibulkchange_list();
            ecsapprovername_list();
            ecsadminteamemailaddress_list();
            reset_overall();
        }

        public void reset_overall()
        {
            id.Text = string.Empty;
            id.Enabled = false;
            projecttype.SelectedIndex = -1;
            requesteddate.CustomFormat = " ";
            requestedtime.CustomFormat = " ";
            requesteddateist.CustomFormat = " ";
            requestedtimeist.CustomFormat = " ";
            requesteddateist.Enabled = false;
            requestedtimeist.Enabled = false;
            originalrequestoremailaddress.Text = string.Empty;
            ecsadminteamemailaddress.SelectedIndex = -1;
            gcidcisid.Text = string.Empty;
            companyname.Text = string.Empty;
            requestid.Text = string.Empty;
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
            ecsapprovername.SelectedIndex = -1;
            uibulkchange.SelectedIndex = -1;
            completiondate.CustomFormat = " ";
            completiontime.CustomFormat = " ";
            noofrequests.Value = 1;
            comments.Text = string.Empty;
            insert.Enabled = true;
            //update.Enabled = false;
            todaysdate.Text = DateTime.Now.ToLongDateString();
            todaysdate.Visible = false;
            datagridview_display_overall();
        }

        private void requesteddate_ValueChanged(object sender, EventArgs e)
        {
            requesteddate.CustomFormat = "dd-MMMM-yyyy";
        }

        private void requesteddate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                requesteddate.CustomFormat = " ";
            }
        }

        private void requestedtime_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                requestedtime.CustomFormat = " ";
            }
        }

        private void requestedtime_MouseDown(object sender, MouseEventArgs e)
        {
            requestedtime.CustomFormat = "HH:mm:ss";
            requestedtime.Text = DateTime.Now.ToLongTimeString();
        }

        private void requesteddateist_ValueChanged(object sender, EventArgs e)
        {
            requesteddateist.CustomFormat = "dd-MMMM-yyyy";
        }

        private void requesteddateist_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                requesteddateist.CustomFormat = " ";
            }
        }

        private void requestedtimeist_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                requestedtimeist.CustomFormat = " ";
            }
        }

        private void requestedtimeist_MouseDown(object sender, MouseEventArgs e)
        {
            requestedtimeist.CustomFormat = "HH:mm:ss";
            requestedtimeist.Text = DateTime.Now.ToLongTimeString();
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

        private void requesteddate_MouseHover(object sender, EventArgs e)
        {
            requesteddate.CustomFormat = "dd-MMMM-yyyy";
        }

        private void requestedtime_MouseHover(object sender, EventArgs e)
        {
            //requestedtime.CustomFormat = "HH:mm:ss";
            //requestedtime.Text = DateTime.Now.ToLongTimeString();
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
                obj_attribute.attribute_project_list(dtaa);
                attribute.DataSource = dtaa;
                attribute.DisplayMember = "Attribute";
                conn.Close();
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details :" + ab.ToString());
            }
        }



        public void projecttype_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            try
            {
                ProjectType obj_projecttype = new ProjectType();
                DataTable dtaa = new DataTable();
                obj_projecttype.projecttype_list(dtaa);
                projecttype.DataSource = dtaa;
                projecttype.DisplayMember = "ProjectType";
                conn.Close();
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details :" + ab.ToString());
            }
        }

        public void ecsapprovername_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            try
            {
                ECSApproverName obj_ecsapprovername = new ECSApproverName();
                DataTable dtaa = new DataTable();
                obj_ecsapprovername.ecsapprovername_project_list(dtaa);
                ecsapprovername.DataSource = dtaa;
                ecsapprovername.DisplayMember = "ECSApproverName";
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
                obj_status.status_project_list(dtaa);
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
                cmd.CommandText = "dbo.usp_ecsworkflow_project_insert_dotnet";
                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 1000);
                cmd.Parameters["@Message"].Direction = ParameterDirection.Output;
                //cmd.Parameters.AddWithValue("@SourceType", sourcetype.Text);
                cmd.Parameters.AddWithValue("@ProjectType", projecttype.Text);
                cmd.Parameters.AddWithValue("@RequestedDate", requesteddate.Value.Date);
                cmd.Parameters.AddWithValue("@RequestedTime", requestedtime.Value.ToLongTimeString());
                //cmd.Parameters.AddWithValue("@RequestedDateIST", DBNull.Value);
                //cmd.Parameters.AddWithValue("@RequestedTimeIST", DBNull.Value);
                if (string.IsNullOrEmpty(originalrequestoremailaddress.Text))
                {
                    cmd.Parameters.AddWithValue("@OriginalRequestorEmailAddress", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@OriginalRequestorEmailAddress", originalrequestoremailaddress.Text);
                }
                cmd.Parameters.AddWithValue("@ECSAdminTeamEmailAddress", ecsadminteamemailaddress.Text);
                if (string.IsNullOrEmpty(gcidcisid.Text))
                {
                    cmd.Parameters.AddWithValue("@GCIDCISID", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@GCIDCISID", gcidcisid.Text);
                }
                if (string.IsNullOrEmpty(companyname.Text))
                {
                    cmd.Parameters.AddWithValue("@CompanyName", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@CompanyName", companyname.Text);
                }
                if (string.IsNullOrEmpty(requestid.Text))
                {
                    cmd.Parameters.AddWithValue("@RequestID", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@RequestID", requestid.Text);
                }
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
                if (projecttype.Text == string.Empty)
                {
                    MessageBox.Show("Please update Request Type");
                }
                else if (requesteddate.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Requested Date");
                }
                else if (requestedtime.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Requested Time");
                }
                else if (string.IsNullOrEmpty(ecsapprovername.Text))
                {
                    MessageBox.Show("Please update ECS Approver Name");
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
                else if (requesteddate.Value.Date > todaysdate.Value.Date)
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
                else if (completiondate.Text.Trim() != string.Empty && requesteddate.Value.Date > completiondate.Value.Date)
                {
                    MessageBox.Show("Requested Date cannot be more than Completion Date");
                }
                else if (queryraiseddate.Text.Trim() != string.Empty && requesteddate.Value.Date > queryraiseddate.Value.Date)
                {
                    MessageBox.Show("Requested Date cannot be more than Query Raised Date");
                }
                else if (queryresolveddate.Text.Trim() != string.Empty && requesteddate.Value.Date > queryresolveddate.Value.Date)
                {
                    MessageBox.Show("Requested Date cannot be more than Query Resolved Date");
                }
                else if (approvalraiseddate.Text.Trim() != string.Empty && requesteddate.Value.Date > approvalraiseddate.Value.Date)
                {
                    MessageBox.Show("Requested Date cannot be more than Approval Raised Date");
                }
                else if (approvalreceiveddate.Text.Trim() != string.Empty && requesteddate.Value.Date > approvalreceiveddate.Value.Date)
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
                else if (queryraiseddate.Text.Trim() != string.Empty && completiondate.Value.Date < queryraiseddate.Value.Date && queryraiseddate.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("Completion Date cannot be less than Query Raised Date");
                }
                else if (queryresolveddate.Text.Trim() != string.Empty && completiondate.Value.Date < queryresolveddate.Value.Date && queryresolveddate.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("Completion Date cannot be less than Query Resolved Date");
                }
                else if (approvalraiseddate.Text.Trim() != string.Empty && completiondate.Value.Date < approvalraiseddate.Value.Date && completiondate.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("Completion Date cannot be less than Approval Raised Date");
                }
                else if (approvalreceiveddate.Text.Trim() != string.Empty && completiondate.Value.Date < approvalreceiveddate.Value.Date && completiondate.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("Completion Date cannot be less than Approval Received Date");
                }
                else if (string.IsNullOrEmpty(ecsadminteamemailaddress.Text))
                {
                    MessageBox.Show("Please update ECS Admin Team Email Address");
                }
                //else if (completiondate.Text.Trim() == string.Empty)
                //{
                //    MessageBox.Show("Please update Completion Date");
                //}
                //else if (completiontime.Text.Trim() == string.Empty)
                //{
                //    MessageBox.Show("Please update Completion Time");
                //}
                else if (status.Text == "Completed" && completiondate.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Completion Date");
                }
                else if (status.Text != "Completed" && completiondate.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("Completion date can be updated only when Status is completed");
                }
                else if (queryraiseddate.Text.Trim() != string.Empty && queryresolveddate.Text.Trim() == string.Empty && completiondate.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("Please update Query Resolved Date");
                }
                else if (approvalraiseddate.Text.Trim() != string.Empty && approvalreceiveddate.Text.Trim() == string.Empty && completiondate.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("Please update Approval Received Date");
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

        private void reset_Click(object sender, EventArgs e)
        {
            reset_overall();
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
                if (string.IsNullOrEmpty(searchbygcidcisid.Text) && string.IsNullOrEmpty(searchbyrequestid.Text) && string.IsNullOrEmpty(searchbycompanyname.Text) && string.IsNullOrEmpty(searchbyworkflowid.Text))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "select top 10 ID,SourceType,ProjectType,AssociateName,RequestedDate,RequestedTime,RequestedDateIST,RequestedTimeIST,OriginalRequestorEmailAddress,ECSAdminTeamEmailAddress,GCIDCISID,CompanyName,RequestID,Attribute,QueryRaisedDate,QueryRaisedTime,QueryResolvedDate,QueryResolvedTime,ApprovalRaisedDate,ApprovalRaisedTime,ApprovalReceivedDate,ApprovalReceivedTime,Status,ECSApproverName,UIBulkChange,CompletionDate,Completiontime,NoOfRequests,Comments from dbo.tbl_ecsworkflow_project_daily_dotnet with(nolock) where IsDeleted = 0 order by id asc";
                }
                else
                {

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "dbo.usp_ecsworkflow_project_datagridview_dotnet";
                    if (string.IsNullOrEmpty(searchbygcidcisid.Text))
                    {
                        cmd.Parameters.AddWithValue("@gcidcisid", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@gcidcisid", searchbygcidcisid.Text);
                    }
                    if (string.IsNullOrEmpty(searchbyrequestid.Text))
                    {
                        cmd.Parameters.AddWithValue("@requestid", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@requestid", searchbyrequestid.Text);
                    }
                    if (string.IsNullOrEmpty(searchbycompanyname.Text))
                    {
                        cmd.Parameters.AddWithValue("@companyname", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@companyname", searchbycompanyname.Text);
                    }
                    if (string.IsNullOrEmpty(searchbyworkflowid.Text))
                    {
                        cmd.Parameters.AddWithValue("@workflowid", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@workflowid", searchbyworkflowid.Text);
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

        private void searchbyrequestid_TextChanged(object sender, EventArgs e)
        {
            datagridview_display_overall();
        }

        private void searchbygcidcisid_TextChanged(object sender, EventArgs e)
        {
            datagridview_display_overall();
        }

        private void searchbycompanyname_TextChanged(object sender, EventArgs e)
        {
            datagridview_display_overall();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start("http://A20-CB-DBSE01P/Reports/report/DRD%20MI%20Mumbai/DRD%20Reports/rpt_SSRS_ECSWorkflow_Project_RawData_DotNet");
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
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = this.dataGridView1.Rows[e.RowIndex];
                    id.Text = row.Cells["txtID"].Value.ToString();
                    projecttype.Text = row.Cells["txtProjectType"].Value.ToString();
                    requesteddate.Text = row.Cells["txtRequestedDate"].Value.ToString();
                    requesteddate.CustomFormat = "dd-MMMM-yyyy";
                    requestedtime.Text = row.Cells["txtRequestedTime"].Value.ToString();
                    requestedtime.CustomFormat = "HH:mm:ss";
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
                    gcidcisid.Text = row.Cells["txtGCIDCISID"].Value.ToString();
                    companyname.Text = row.Cells["txtCompanyName"].Value.ToString();
                    requestid.Text = row.Cells["txtRequestID"].Value.ToString();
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
                //update.Enabled = true;
                //insert.Enabled = false;
            }
            else
            {
                id.Focus();
                //insert.Enabled = true;
                //update.Enabled = false;
            }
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
                cmd.CommandText = "dbo.usp_ecsworkflow_project_update_dotnet";
                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 1000);
                cmd.Parameters["@Message"].Direction = ParameterDirection.Output;
                //cmd.Parameters.AddWithValue("@SourceType", sourcetype.Text);
                cmd.Parameters.AddWithValue("@ID",id.Text);
                cmd.Parameters.AddWithValue("@ProjectType", projecttype.Text);
                cmd.Parameters.AddWithValue("@RequestedDate", requesteddate.Value.Date);
                cmd.Parameters.AddWithValue("@RequestedTime", requestedtime.Value.ToLongTimeString());
                //cmd.Parameters.AddWithValue("@RequestedDateIST", DBNull.Value);
                //cmd.Parameters.AddWithValue("@RequestedTimeIST", DBNull.Value);
                if (string.IsNullOrEmpty(originalrequestoremailaddress.Text))
                {
                    cmd.Parameters.AddWithValue("@OriginalRequestorEmailAddress", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@OriginalRequestorEmailAddress", originalrequestoremailaddress.Text);
                }
                cmd.Parameters.AddWithValue("@ECSAdminTeamEmailAddress", ecsadminteamemailaddress.Text);
                if (string.IsNullOrEmpty(gcidcisid.Text))
                {
                    cmd.Parameters.AddWithValue("@GCIDCISID", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@GCIDCISID", gcidcisid.Text);
                }
                if (string.IsNullOrEmpty(companyname.Text))
                {
                    cmd.Parameters.AddWithValue("@CompanyName", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@CompanyName", companyname.Text);
                }
                if (string.IsNullOrEmpty(requestid.Text))
                {
                    cmd.Parameters.AddWithValue("@RequestID", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@RequestID", requestid.Text);
                }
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
                if (projecttype.Text == string.Empty)
                {
                    MessageBox.Show("Please update Request Type");
                }
                else if (requesteddate.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Requested Date");
                }
                else if (requestedtime.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Requested Time");
                }
                else if (string.IsNullOrEmpty(ecsapprovername.Text))
                {
                    MessageBox.Show("Please update ECS Approver Name");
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
                else if (requesteddate.Value.Date > todaysdate.Value.Date)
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
                else if (completiondate.Text.Trim() != string.Empty && requesteddate.Value.Date > completiondate.Value.Date)
                {
                    MessageBox.Show("Requested Date cannot be more than Completion Date");
                }
                else if (queryraiseddate.Text.Trim() != string.Empty && requesteddate.Value.Date > queryraiseddate.Value.Date)
                {
                    MessageBox.Show("Requested Date cannot be more than Query Raised Date");
                }
                else if (queryresolveddate.Text.Trim() != string.Empty && requesteddate.Value.Date > queryresolveddate.Value.Date)
                {
                    MessageBox.Show("Requested Date cannot be more than Query Resolved Date");
                }
                else if (approvalraiseddate.Text.Trim() != string.Empty && requesteddate.Value.Date > approvalraiseddate.Value.Date)
                {
                    MessageBox.Show("Requested Date cannot be more than Approval Raised Date");
                }
                else if (approvalreceiveddate.Text.Trim() != string.Empty && requesteddate.Value.Date > approvalreceiveddate.Value.Date)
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
                else if (queryraiseddate.Text.Trim() != string.Empty && completiondate.Value.Date < queryraiseddate.Value.Date && queryraiseddate.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("Completion Date cannot be less than Query Raised Date");
                }
                else if (queryresolveddate.Text.Trim() != string.Empty && completiondate.Value.Date < queryresolveddate.Value.Date && queryresolveddate.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("Completion Date cannot be less than Query Resolved Date");
                }
                else if (approvalraiseddate.Text.Trim() != string.Empty && completiondate.Value.Date < approvalraiseddate.Value.Date && completiondate.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("Completion Date cannot be less than Approval Raised Date");
                }
                else if (approvalreceiveddate.Text.Trim() != string.Empty && completiondate.Value.Date < approvalreceiveddate.Value.Date && completiondate.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("Completion Date cannot be less than Approval Received Date");
                }
                else if (string.IsNullOrEmpty(ecsadminteamemailaddress.Text))
                {
                    MessageBox.Show("Please update ECS Admin Team Email Address");
                }
                //else if (completiondate.Text.Trim() == string.Empty)
                //{
                //    MessageBox.Show("Please update Completion Date");
                //}
                //else if (completiontime.Text.Trim() == string.Empty)
                //{
                //    MessageBox.Show("Please update Completion Time");
                //}
                else if (status.Text == "Completed" && completiondate.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Completion Date");
                }
                else if (status.Text != "Completed" && completiondate.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("Completion date can be updated only when Status is completed");
                }
                else if (queryraiseddate.Text.Trim() != string.Empty && queryresolveddate.Text.Trim() == string.Empty && completiondate.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("Please update Query Resolved Date");
                }
                else if (approvalraiseddate.Text.Trim() != string.Empty && approvalreceiveddate.Text.Trim() == string.Empty && completiondate.Text.Trim() != string.Empty)
                {
                    MessageBox.Show("Please update Approval Received Date");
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

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form5 obj_form5 = new Form5();
            obj_form5.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form6 obj_form6 = new Form6();
            obj_form6.Show();
        }

        private void searchbyworkflowid_TextChanged(object sender, EventArgs e)
        {
            datagridview_display_overall();
        }
    }
}
