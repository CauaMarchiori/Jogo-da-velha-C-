using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace Prjt_JogoDaVelha
{
    public partial class FrmJogoDaVelha : Form
    {
        int O = 0;
        int X = 0;
        int emp = 0;
        bool xis = true;
        public FrmJogoDaVelha()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void LblX_Click(object sender, EventArgs e)
        {

        }

        private void LblO_Click(object sender, EventArgs e)
        {

        }

        private void FrmJogoDaVelha_Load(object sender, EventArgs e)
        {
            LblJogou.Text = "X é sua vez";
            B11.Click += new EventHandler(BClick);
            B12.Click += new EventHandler(BClick);
            B13.Click += new EventHandler(BClick);
            B21.Click += new EventHandler(BClick);
            B22.Click += new EventHandler(BClick);
            B23.Click += new EventHandler(BClick);
            B31.Click += new EventHandler(BClick);
            B32.Click += new EventHandler(BClick);
            B33.Click += new EventHandler(BClick);

            foreach (Control item in this.Controls)
            {
                item.TabStop = false;

            }

        }
        private void BClick(object sender, EventArgs e)
        {
            ((Button)sender).Text = this.xis ? "X" : "O";
            ((Button)sender).Enabled = false;

            VerificaGanhador();

            xis = !xis;
            LblJogou.Text = string.Format("{0} é sua vez", this.xis ? "X" : "O");

        }
        private void VerificaGanhador()
        {
            if (
                B11.Text != string.Empty && B11.Text == B12.Text && B12.Text == B13.Text ||
                B21.Text != string.Empty && B21.Text == B22.Text && B22.Text == B23.Text ||
                B31.Text != string.Empty && B31.Text == B32.Text && B32.Text == B33.Text ||

                B11.Text != string.Empty && B11.Text == B21.Text && B21.Text == B31.Text ||
                B12.Text != string.Empty && B12.Text == B22.Text && B22.Text == B32.Text ||
                B13.Text != string.Empty && B13.Text == B23.Text && B23.Text == B33.Text ||

                B11.Text != string.Empty && B11.Text == B22.Text && B22.Text == B33.Text ||
                B13.Text != string.Empty && B13.Text == B22.Text && B22.Text == B31.Text
                )
            {
                MessageBox.Show(string.Format("{0} ganhou", xis ? "X" : "0"),
                    "Temos um ganhador", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (xis == true)
                {
                    X += 1;
                    LblX.Text = Convert.ToString(X);
                }
                else if (xis == false) 
                {
                    O += 1;
                    LblO.Text = Convert.ToString(O);
                }
                Reiniciar();
            }
            else
            {
                VerificaEmpate();
            }
        }
        private void Reiniciar()
        {
            foreach (Control item in this.Controls)
            {
                if (item is Button)
                {
                    item.Enabled = true;
                    item.Text = string.Empty;
                }
            }
            LblJogou.Text = "X é a sua vez";
        }

        private void VerificaEmpate()
        {
            bool todosDesabilitados = true;
            foreach (Control item in this.Controls)
            {
                if (item is Button && item.Enabled)
                {
                    todosDesabilitados = false;
                    break;
                }
            }
            if (todosDesabilitados)
            {
                emp += 1;
                lblEmp.Text = Convert.ToString(emp);
                MessageBox.Show("Deu velha!", "Ops!!!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Reiniciar();
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}