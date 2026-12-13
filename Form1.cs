namespace Task2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void txtNumberOne_TextChanged(object sender, EventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtNumberTwo_TextChanged(object sender, EventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnResult_Click(object sender, EventArgs e)
        {
            int numberOne = int.Parse(txtNumberOne.Text);
            int numberTwo = int.Parse(txtNumberTwo.Text);

            int answer = 0;

            if (cmbCommand.Text == "+")
            {
                answer = numberOne + numberTwo;
            }
            else if (cmbCommand.Text == "-")
            {
                answer = numberOne - numberTwo;
            }
            else if (cmbCommand.Text == "*")
            {
                answer = numberOne * numberTwo;
            }
            else if (cmbCommand.Text == "/")
            {
                answer = numberOne / numberTwo;
            }

            lblAnswer.Text = answer.ToString();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtNumberOne.Text = "0";
            txtNumberTwo.Text = "0";
            cmbCommand.SelectedIndex = -1;
            lblAnswer.Text = "0";
        }

        private void cmbCommand_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblAnswer_Click(object sender, EventArgs e)
        {

        }
    }
}
