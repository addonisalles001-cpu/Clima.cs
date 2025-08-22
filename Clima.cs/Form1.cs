using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Clima.cs
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void bxtVerificar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txbTemperatura.Text))
            {
                MessageBox.Show("Por favor, digite uma temperatura.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (double.TryParse(txbTemperatura.Text, out double temperatura))
            {
                if (temperatura < 15)
                {
                    pibResultado.Image = Properties.Resources.frio;
                }
                else if (temperatura >= 15 && temperatura <= 30)
                {
                    pibResultado.Image = Properties.Resources.nuvens;
                }
                else
                {
                    pibResultado.Image = Properties.Resources.calor;
                }
            }
            else
            {
                // Se não conseguir converter
                MessageBox.Show("Digite apenas números válidos (ex: 25,5).", "Erro",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

    

