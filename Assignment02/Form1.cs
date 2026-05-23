namespace Assignment02
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnEvaluate_Click(object sender, EventArgs e)
        {
            try
            {
                double a = double.Parse(txtA.Text);
                double b = double.Parse(txtB.Text);
                double m = double.Parse(txtM.Text);
                double c = double.Parse(txtC.Text);
                double d = double.Parse(txtD.Text);
                double n = double.Parse(txtN.Text);

                double determinant = (a * d) - (b * c);

                if (determinant == 0)
                {
                    lblX.Text = "No unique solution";
                    lblY.Text = "Determinant is zero";
                    return;
                }

                // Cramer's rule matrix calculations
                double x = ((m * d) - (b * n)) / determinant;
                double y = ((a * n) - (m * c)) / determinant;

                lblX.Text = $"x = {x}";
                lblY.Text = $"y = {y}";
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numerical values for all coefficients.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            txtA.Clear();
            txtB.Clear();
            txtM.Clear();
            txtC.Clear();
            txtD.Clear();
            txtN.Clear();

            lblX.Text = "ax + by = m";
            lblY.Text = "cx + dy = n";
            txtA.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
             this.Close();
        }
    }
}
