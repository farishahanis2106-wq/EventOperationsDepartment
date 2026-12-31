
using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EventOperationsDepartment
{
    public partial class CrewManagement : System.Web.UI.Page
    {
        string connectionString =
            ConfigurationManager.ConnectionStrings["EventDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCrew();
            }
        }

        // Display all crew records
        private void LoadCrew()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Crew";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();

                da.Fill(dt);

                gvCrew.DataSource = dt;
                gvCrew.DataBind();
            }
        }

        // Search crew by name or ID
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT * FROM Crew
                                 WHERE crewName LIKE @search
                                 OR CAST(CrewID AS VARCHAR) LIKE @search";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue(
                    "@search", "%" + txtSearch.Text.Trim() + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                da.Fill(dt);

                gvCrew.DataSource = dt;
                gvCrew.DataBind();
            }
        }

        // View all crew
        protected void btnViewAll_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            LoadCrew();
        }

        // go to Add Crew page
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Response.Redirect("CrewInfo.aspx");
        }

        // bagi editing
        protected void gvCrew_editRow(object sender, GridViewEditEventArgs e)
        {
            gvCrew.EditIndex = e.NewEditIndex;
            LoadCrew();
        }

        // cancel edit
        protected void gvCrew_cancelEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvCrew.EditIndex = -1;
            LoadCrew();
        }

        // update crew information
        protected void gvCrew_updateRow(object sender, GridViewUpdateEventArgs e)
        {
            int crewID = Convert.ToInt32(
                gvCrew.DataKeys[e.RowIndex].Value);

            GridViewRow row = gvCrew.Rows[e.RowIndex];

            string name = ((TextBox)row.Cells[1].Controls[0]).Text;
            string email = ((TextBox)row.Cells[2].Controls[0]).Text;
            string phone = ((TextBox)row.Cells[3].Controls[0]).Text;
            string gender = ((TextBox)row.Cells[4].Controls[0]).Text;
            string position = ((TextBox)row.Cells[5].Controls[0]).Text;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Crew
                                 SET crewName=@name,
                                     crewEmail=@email,
                                     crewPhoneNum=@phone,
                                     crewGender=@gender,
                                     crewPosition=@position
                                 WHERE CrewID=@id";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@phone", phone);
                cmd.Parameters.AddWithValue("@gender", gender);
                cmd.Parameters.AddWithValue("@position", position);
                cmd.Parameters.AddWithValue("@id", crewID);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            gvCrew.EditIndex = -1;
            LoadCrew();
        }

        // Delete crew record
        protected void gvCrew_deleteRow(object sender, GridViewDeleteEventArgs e)
        {
            int crewID = Convert.ToInt32(
                gvCrew.DataKeys[e.RowIndex].Value);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Crew WHERE CrewID=@id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", crewID);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            LoadCrew();
        }
    }
}
