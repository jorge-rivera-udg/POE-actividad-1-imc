/**
 * RIVERA ANDRADE JORGE
 */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IMC
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double altura;
            double peso;
            try
            {
                altura = double.Parse(txtEstatura.Text);

            }
            catch (FormatException)
            {
                lblErrores.Text = "Formato de estatura\nno válido. Por favor,\nintroduzca un\nnúmero válido.";
                txtEstatura.Text = "";
                return;
            }
            try
            {
                peso = TextToNumberUtils.ParseDouble(txtPeso.Text);
            }
            catch (FormatException)
            {
                lblErrores.Text = "Formato de peso\nno válido. Por favor,\nintroduzca un\nnúmero válido.";
                txtPeso.Text = "";
                return;
            }
            if(altura <= 0)
            {
                lblErrores.Text = "La estatura debe ser\nun número positivo.";
                txtEstatura.Text = "";
                return;
            }
            if(peso <= 0)
            {
                lblErrores.Text = "El peso debe ser\nun número positivo.";
                txtPeso.Text = "";
                return;
            }
            double imc = calcularIMC(peso, altura);
            Console.WriteLine(imc);

            string categoria = determinarCategoriaIMC(imc);
            Console.WriteLine(categoria);

            lblResultado.Text = string.Format("IMC: {0:F2},\nCategoría: {1}", 
                imc.ToString("N",new CultureInfo("en-US")), categoria);
        }

        private string determinarCategoriaIMC(double imc)
        {
            if (imc < 18.5)
            {
                return "Bajo peso";
            }
            else if (imc >= 18.5 && imc < 24.9)
            {
                return "Peso normal";
            }
            else if (imc >= 25 && imc < 29.9)
            {
                return "Sobrepeso";
            }
            else if (imc >= 30 && imc < 34.9)
            {
                return "Obesidad grado I";
            }
            else if (imc >= 35 && imc < 39.9)
            {
                return "Obesidad grado II";
            }
            else
            {
                return "Obesidad grado III (Morbida)";
            }
        }

        private double calcularIMC(double peso, double estatura)
        {
            return (peso / (estatura * estatura));
        }
    }
}
