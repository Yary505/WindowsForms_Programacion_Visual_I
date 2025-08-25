using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IMC
{
    public partial class Form1 : Form
    {
        int contaa = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void botcalcular_Click(object sender, EventArgs e)
        {
            double peso, altura;
            double imc;
            peso = double.Parse(CtPeso.Text);
            altura = double.Parse(CtAltura.Text);
            
            imc = peso / (altura * altura);
           
            if (imc < 16)
            {
                MessageBox.Show("Tu indice de masa corporal es " + imc.ToString("F2") + " (Delgadez Severa) ");
            }
            else
            {
                if (imc < 16 || imc < 18.5)
                {
                    MessageBox.Show("Tu indice de masa corporal es " + imc.ToString("F2") + " (Delgadez Moderna) ");
                }
                else
                {
                    if (imc < 18.5 || imc < 25)
                        MessageBox.Show("Tu indice de masa corporal es " + imc.ToString("F2") + " (Peso Normal) ");
                    else
                    {
                        if (imc < 25 ||  imc < 30)
                            MessageBox.Show("Tu indice de masa corporal es: " + imc.ToString("F2") + " (Sobrepeso) ");
                        else
                        {
                            if (imc < 30 || imc < 35)
                                MessageBox.Show("Tu indice de masa corporal es: " + imc.ToString("F2") + " (Obesidad Grado1) ");
                            else
                            {
                                if (imc <35 || imc < 40)
                                    MessageBox.Show("Tu indice de masa corporal es: " + imc.ToString("F2") + "(Obesidad Grado2) ");
                                else
                                {
                                    if(imc > 40)
                                    MessageBox.Show("Tu indice de masa corporal es: " + imc.ToString("F2") + "Obesidad Grado 3) ");
                                }
                            }
                        }
                    }
                }

                
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            contaa++;
            Ctconta.Text= contaa.ToString();
        }

        private void tFar_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
        int intentos = 3;
        private void btIniciar_Click(object sender, EventArgs e)
        {

            string usuario, clave;
            usuario = tUsuario.Text;
            clave = tClave.Text;
            if (usuario == "admin" && clave == "admin123")
            {
                MessageBox.Show("Bienvenido al Sistema " + tUsuario);
                intentos = 3;
            }
            else
            {
                intentos--;
                if (intentos > 0)
                {
                    MessageBox.Show("Datos Incorrectos, te quedan " + intentos + " intentos");
                }
                else
                {
                    MessageBox.Show("Has agotado los intentos");
                        this.Close();
                }
            }
               
        }

        private void tUsuario_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click_1(object sender, EventArgs e)
        {

        }

        private void botonCelsius_Click(object sender, EventArgs e)
        {
            double c = double.Parse(texCelsius.Text);
            double f = (c * 9 / 5) + 32;
            texFahrenheit.Text = f.ToString("F2");
        }

        private void botonFahrenheit_Click(object sender, EventArgs e)
        {
            double f = double.Parse(texFahrenheit.Text);
            double c = (f - 32) * 5 / 9;
            texCelsius.Text = c.ToString("F2");
        }
    }
}
