using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Faixa_Etaria
{
    public partial class frmAgeGroup : Form
    {
        public frmAgeGroup()
        {
            InitializeComponent();
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            int yearNow, yearBorn, age;

            yearNow = Convert.ToInt32(txtYearNow.Text);
            yearBorn = Convert.ToInt32(txtYearBorn.Text);

            age = yearNow - yearBorn;

            //Determinando Variaveis para Calculo

            if (age <= 12)
            {
                lblResult.Text = $"Você tem {age} anos, você é uma criança.";
                MessageBox.Show("Você é uma criança!", "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            else if (age >= 13 && age <= 17)
            {
                lblResult.Text = $"Você tem {age} anos, você é um adolescente.";
                MessageBox.Show("Você é um adolescente!", "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            else if (age >= 18 && age <= 59)
            {
                lblResult.Text = $"Você tem {age} anos, você é um adulto.";
                MessageBox.Show("Você é um adulto!", "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (age >= 60 && age <= 100)
            {
                lblResult.Text = $"Você tem {age} anos, você é um idoso.";
                MessageBox.Show("Você é um idoso!", "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                lblResult.Text = $"Já Chegou o Novo Mundo, você está com {age} anos, " +
                    $"E você ganhou a Vida Eterna!";
                MessageBox.Show("Já Chegou o Novo Mundo!", "E Você ganhou a Vida Eterna!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            lblResult.Text = string.Empty;
            txtYearNow.Clear();
            txtYearBorn.Clear();
            txtYearNow.Focus();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
