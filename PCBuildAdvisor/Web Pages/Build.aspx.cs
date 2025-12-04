using PCBuildAdvisor.DAL;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;

namespace PCBuildAdvisor.Web_Pages
{
    public partial class Build : Page
    {
        ComponentDAL compDAL = new ComponentDAL();

        private static int selCPU, selGPU, selMB, selRAM, selStor, selPSU, selCase;
        private static int totalBuildCost;

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            pnlResult.Visible = false;

            int budget;
            string budgetInput = txtBudget.Text;
            if (!int.TryParse(budgetInput, out budget) || budget < 500)
            {
                lblError.Text = "Please enter a valid budget (Minimum $500).";
                return;
            }

            decimal targetCPUPrice, targetGPUPrice;

            if (rbGaming.Checked)
            {
                targetCPUPrice = (decimal)(budget * 0.20);
                targetGPUPrice = (decimal)(budget * 0.45);
            }
            else if (rbCreation.Checked)
            {
                targetCPUPrice = (decimal)(budget * 0.35);
                targetGPUPrice = (decimal)(budget * 0.30);
            }
            else
            {
                targetCPUPrice = (decimal)(budget * 0.30);
                targetGPUPrice = (decimal)(budget * 0.15);
            }

            try
            {
                DataTable dtCPU = compDAL.GetAllCPUs();
                DataRow cpuRow = FindBestComponent(dtCPU, targetCPUPrice);
                if (cpuRow == null) throw new Exception("No CPU found within budget.");

                selCPU = Convert.ToInt32(cpuRow["Component_ID"]);
                int socketId = Convert.ToInt32(cpuRow["CPU_Socket_ID"]);
                lblCPU.Text = cpuRow["Component_Name"].ToString();
                lblCPUPrice.Text = cpuRow["Component_Price"].ToString();

                DataTable dtGPU = compDAL.GetAllGPUs();
                DataRow gpuRow = FindBestComponent(dtGPU, targetGPUPrice);
                if (gpuRow == null) gpuRow = FindCheapestComponent(dtGPU); 

                selGPU = Convert.ToInt32(gpuRow["Component_ID"]);
                lblGPU.Text = gpuRow["Component_Name"].ToString();
                lblGPUPrice.Text = gpuRow["Component_Price"].ToString();

                DataTable dtMB = compDAL.GetAllMotherboards();
                DataRow[] compatibleMBs = dtMB.Select("MB_Socket_ID = " + socketId);

                if (compatibleMBs.Length == 0) throw new Exception("No compatible Motherboard found for this CPU.");

                DataRow mbRow = compatibleMBs[0];
                selMB = Convert.ToInt32(mbRow["Component_ID"]);
                string ramType = mbRow["MB_MemoryType"].ToString(); 
                lblMobo.Text = mbRow["Component_Name"].ToString();
                lblMoboPrice.Text = mbRow["Component_Price"].ToString();

                DataTable dtRAM = compDAL.GetAllRAM();
                DataRow[] compatibleRAM = dtRAM.Select($"RAM_MemoryType = '{ramType}'");

                if (compatibleRAM.Length == 0) throw new Exception($"No {ramType} RAM found.");

                DataRow ramRow = compatibleRAM[0];
                selRAM = Convert.ToInt32(ramRow["Component_ID"]);
                lblRAM.Text = ramRow["Component_Name"].ToString();
                lblRAMPrice.Text = ramRow["Component_Price"].ToString();

                DataRow storageRow = FindCheapestComponent(compDAL.GetAllStorage());
                selStor = Convert.ToInt32(storageRow["Component_ID"]);
                lblStorage.Text = storageRow["Component_Name"].ToString();
                lblStoragePrice.Text = storageRow["Component_Price"].ToString();

                DataRow psuRow = FindCheapestComponent(compDAL.GetAllPSU());
                selPSU = Convert.ToInt32(psuRow["Component_ID"]);
                lblPSU.Text = psuRow["Component_Name"].ToString();
                lblPSUPrice.Text = psuRow["Component_Price"].ToString();

                DataRow caseRow = FindCheapestComponent(compDAL.GetAllChassis());
                selCase = Convert.ToInt32(caseRow["Component_ID"]);
                lblCase.Text = caseRow["Component_Name"].ToString();
                lblCasePrice.Text = caseRow["Component_Price"].ToString();

                totalBuildCost =
                    Convert.ToInt32(cpuRow["Component_Price"]) +
                    Convert.ToInt32(gpuRow["Component_Price"]) +
                    Convert.ToInt32(mbRow["Component_Price"]) +
                    Convert.ToInt32(ramRow["Component_Price"]) +
                    Convert.ToInt32(storageRow["Component_Price"]) +
                    Convert.ToInt32(psuRow["Component_Price"]) +
                    Convert.ToInt32(caseRow["Component_Price"]);

                litTotalCost.Text = totalBuildCost.ToString();
                pnlResult.Visible = true;

                if (totalBuildCost > budget)
                {
                    lblError.Text = $"Note: This build exceeds your budget by ${totalBuildCost - budget}. Try increasing budget.";
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "Build Error: " + ex.Message;
            }
        }

        private DataRow FindBestComponent(DataTable dt, decimal targetPrice)
        {
            if (dt.Rows.Count == 0) return null;
            DataRow bestRow = null;
            decimal smallestDiff = decimal.MaxValue;

            foreach (DataRow row in dt.Rows)
            {
                decimal price = Convert.ToDecimal(row["Component_Price"]);
                decimal diff = Math.Abs(price - targetPrice);
                if (diff < smallestDiff)
                {
                    smallestDiff = diff;
                    bestRow = row;
                }
            }
            return bestRow;
        }

        private DataRow FindCheapestComponent(DataTable dt)
        {
            if (dt.Rows.Count == 0) return null;
            DataView dv = dt.DefaultView;
            dv.Sort = "Component_Price ASC";
            return dv.ToTable().Rows[0];
        }

        protected void btnSaveBuild_Click(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                string script = "alert('You must be logged in to save builds!'); window.location='Login.aspx';";
                ScriptManager.RegisterStartupScript(this, GetType(), "LoginReq", script, true);
                return;
            }

            int userId = Convert.ToInt32(Session["UserID"]);
            string useCase = rbGaming.Checked ? "Gaming" : (rbCreation.Checked ? "Content Creation" : "Office");

            int caseId = rbGaming.Checked ? 1 : (rbCreation.Checked ? 2 : 3);
            string buildName = $"My {useCase} Build";

            try
            {
                compDAL.SaveBuild(userId, caseId, buildName, useCase,
                                  selCPU, selGPU, selMB, selRAM, selStor,
                                  null, selPSU, selCase, null, totalBuildCost);

                string script = "alert('Build Saved Successfully!');";
                ScriptManager.RegisterStartupScript(this, GetType(), "SaveSuccess", script, true);
            }
            catch (Exception ex)
            {
                string script = "alert('Error Saving: " + ex.Message.Replace("'", "") + "');";
                ScriptManager.RegisterStartupScript(this, GetType(), "SaveErr", script, true);
            }
        }
    }
}