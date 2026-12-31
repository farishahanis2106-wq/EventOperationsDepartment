
using System;
using System.Web.UI;

namespace EventOperationsDepartment
{
    public partial class CrewInfo : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        // Save Crew Information
        protected void btnSave_Click(object sender, EventArgs e)
        {
            // Get information from the form
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string gender = rblGender.SelectedValue;
            string position = ddlPosition.SelectedValue;

            // Validate Full Name
            if (name == "")
            {
                ShowMessage("Please enter crew name.");
                return;
            }

            // Validate Email
            if (email == "")
            {
                ShowMessage("Please enter email address.");
                return;
            }

            if (!email.Contains("@") || !email.Contains("."))
            {
                ShowMessage("Please enter a valid email address.");
                return;
            }

            // Validate Phone Number
            if (phone == "")
            {
                ShowMessage("Please enter phone number.");
                return;
            }

            // Validate Gender
            if (gender == "")
            {
                ShowMessage("Please select gender.");
                return;
            }

            // Validate Position
            if (position == "")
            {
                ShowMessage("Please select crew position.");
                return;
            }

            // Database connection will be added later
            ShowMessage("All information is valid! Database connection is not ready yet.");
        }

        // Display validation message
        private void ShowMessage(string message)
        {
            ClientScript.RegisterStartupScript(
                this.GetType(),
                "alert",
                "alert('" + message + "');",
                true
            );
        }

        // Cancel and return to Crew Management
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("CrewManagement.aspx");
        }
    }
}
