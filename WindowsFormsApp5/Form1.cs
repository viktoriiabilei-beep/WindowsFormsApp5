using System;
using System.Text; 
using System.Windows.Forms;

namespace WindowsFormsApp5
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
        private void btnStart_Click(object sender, EventArgs e)
        {
            
            if (listBoxStrings.SelectedIndex == -1)
            {
                MessageBox.Show("Будь ласка, оберіть рядок зі списку!");
                return;
            }

         
            string sourceString = listBoxStrings.SelectedItem.ToString();

            
            int i, j;
            if (!int.TryParse(txtI.Text, out i) || !int.TryParse(txtJ.Text, out j))
            {
                MessageBox.Show("Введіть коректні числові значення для i та j!");
                return;
            }

           
            int indexI = i - 1;
            int indexJ = j - 1;

    
            if (indexI < 0 || indexI >= sourceString.Length || indexJ < 0 || indexJ >= sourceString.Length)
            {
                MessageBox.Show("Індекси i або j виходять за межі довжини рядка!");
                return;
            }

            
            StringBuilder sb = new StringBuilder(sourceString);

            
            char temp = sb[indexI];
           
            sb[indexI] = sb[indexJ];
            
            sb[indexJ] = temp;

           
            lblResult.Text = "Результат: " + sb.ToString();
        }
    }
}
