using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LifeDecisionSupportSystem_FunctionBased
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
        private bool IsEmpty(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private bool IsNumeric(string input)
        {
            double number;
            return double.TryParse(input, out number);
        }
        private string CheckAffordability(double budget, double cost)
        {
            if (cost > budget)
            {
                return "Not Affordable"; // Cost exceeds what you have
            }
            else if (cost >= budget * 0.8)
            {
                return "Critical"; // Cost is within 80-100% of budget (risky)
            }
            else
            {
                return "Affordable"; // Plenty of room in the budget
            }
        }

        private string EvaluateUrgency(string urgency, int importance)
        {
            int urgencyValue;
            switch (urgency)
            {
                case "High":
                    urgencyValue = 3;
                    break;
                case "Medium":
                    urgencyValue = 2;
                    break;
                case "Low":
                    urgencyValue = 1;
                    break;
                default:
                    urgencyValue = 0;
                    break;
            }
            

            return (urgencyValue * importance).ToString();
        }

        private string EvaluateRisk(string riskLevel)
        {
            switch (riskLevel)
            {
                case "High":
                    return "High Risk";
                case "Medium":
                    return "Moderate";
                case "Low":
                    return "Safe";
                default:
                    return "Unknown Risk Level";
            }
        }
        private string GenerateDecision(string affordability, string risk, int priorityScore)
        {
            if (affordability == "Not Affordable")
            {
                return "Not Recommended";
            }
            else if (affordability == "Critical" || risk == "High Risk" || priorityScore < 10)
            {
                return "Delay Decision";
            }

            else if (risk == "Moderate" || priorityScore < 15)
            {
                return "Proceed with Caution";
            }
            else
            {
                return "Proceed Immediately";
            }

        }

        private string GenerateExplanation(string decision, string affordability, string risk, int priorityScore)
        {
            if (decision == "Not Recommended")
            {
                return $"This is not recommended because it is {affordability}.";
            }
            else if (decision == "Delay Decision")
            {
                return $"You should wait because the financial status is {affordability} but/or risk is {risk}, and priority score is {priorityScore}/30.";
            }
            else if (decision == "Proceed Immediately")
            {
                return "Everything looks great! The cost is manageable and the risk is low.";
            }
            else
            {
                return "You can go ahead, but keep a close eye on your expenses and risks.";
            }
        }

        private void DisplayResult(string affordability, string priority, string risk, string decision, string explanation)
        {
            AffordabilityResultTBX.Text = affordability;
            PriorityTBX.Text = priority;
            RiskResultTBX.Text = risk;
            FinalTBX.Text = decision;
            ExplanationTBX.Text = explanation;
        }
        private void Evaluate_Button_Click(object sender, EventArgs e)
        {
            if (IsEmpty(BudgetTBX.Text) || IsEmpty(EstimatedTBX.Text) || IsEmpty(UrgencyCBX.Text)
                || IsEmpty(ImportanceCBX.Text) || IsEmpty(RiskCBX.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }
            if (!IsNumeric(BudgetTBX.Text) || !IsNumeric(EstimatedTBX.Text) || !IsNumeric(ImportanceCBX.Text))
            {
                MessageBox.Show("Please enter valid numeric values for Budget, Estimated Time, and Importance.");
                return;
            }
            double budget = double.Parse(BudgetTBX.Text);
            double cost = double.Parse(EstimatedTBX.Text);
            int importance = int.Parse(ImportanceCBX.Text);

            string affordability = CheckAffordability(budget, cost);
            string priority = EvaluateUrgency(UrgencyCBX.Text, importance); // Renamed function
            string risk = EvaluateRisk(RiskCBX.Text);

            string decision = GenerateDecision(affordability, risk, int.Parse(priority));
            string explanation = GenerateExplanation(decision, affordability, risk, int.Parse(priority));
            DisplayResult(affordability, priority, risk, decision, explanation);
        }

        public void Reset()
        {
            AffordabilityResultTBX.Clear();
            PriorityTBX.Clear();
            RiskResultTBX.Clear();
            FinalTBX.Clear();
            ExplanationTBX.Clear();
            BudgetTBX.Clear();
            EstimatedTBX.Clear();
            UrgencyCBX.SelectedIndex = -1;
            ImportanceCBX.SelectedIndex = -1;
            RiskCBX.SelectedIndex = -1;
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Reset();
        }
    }
}
