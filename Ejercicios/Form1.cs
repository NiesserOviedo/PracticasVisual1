using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicios
{
    public partial class Form1 : Form
    {
        int contador = 0;

        public Form1()
        {
            InitializeComponent();
            this.AcceptButton = btnCalcularIMC;
        }

        private void btnCalcularIMC_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtPeso.Text, out double peso) &&
                double.TryParse(txtAltura.Text, out double altura) &&
                altura > 0)
            {
                double imc = peso / (altura * altura);
                string categoria;

                if (imc <= 16)
                    categoria = "Delgadez Severa";
                else if (imc > 16 && imc < 18.5)
                    categoria = "Delgadez Moderada";
                else if (imc >= 18.5 && imc < 25)
                    categoria = "Peso Normal";
                else if (imc >= 25 && imc < 30)
                    categoria = "Sobrepeso";
                else if (imc >= 30 && imc < 35)
                    categoria = "Obesidad Grado 1";
                else if (imc >= 35 && imc < 40)
                    categoria = "Obesidad Grado 2";
                else
                    categoria = "Obesidad Grado 3";

                lblResultadoIMC.Text = $"IMC: {imc:F2} - {categoria}";
            }
            else
            {
                lblResultadoIMC.Text = "❌ Datos inválidos";
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnContar_Click(object sender, EventArgs e)
        {
            contador++;
            lblContador.Text = $"Clics: {contador}";
        }

        private void btnConvertirTemp_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtTemp.Text, out double valor))
            {
                if (cmbEscala.SelectedIndex == 0)
                    lblResultadoTemp.Text = $"{(valor * 9 / 5) + 32:F2} °F";
                else
                    lblResultadoTemp.Text = $"{(valor - 32) * 5 / 9:F2} °C";
            }
            else
            {
                lblResultadoTemp.Text = "❌ Ingrese un número válido";
            }
        }

    }
}
