using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Prg_V3.FE
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btComparar_Click(object sender, EventArgs e)
        {
            try
            {
                //int dato1 = int.Parse(txtDato1.Text);
                int dato1 = Convert.ToInt32(txtDato1.Text);
                int dato2 = Convert.ToInt32(txtDato2.Text);

                if (dato1 == dato2)
                {
                    lblSalida.Text = "Los datos ingresados son iguales";
                }
                else
                {
                    lblSalida.Text = "Los datos ingresados son distintos";
                }

                //if (dato1 == dato2)
                //{
                //    lblSalida.Text = "Los datos ingresados son iguales";
                //}
                //else if (dato1 > dato2)
                //{
                //    lblSalida.Text = "El Dato1 " + dato1 + " es mayor al dato2 " + dato2;
                //}
                //else if (dato1 < dato2)
                //{
                //    lblSalida.Text = "El Dato1 " + dato1 + " es menor al dato2 " + dato2;
                //}
            }
            catch (Exception error)
            {

                lblSalida.Text = "Error: Uno de los valores no es un número ";
            }
        }

        private void btDividir_Click(object sender, EventArgs e)
        {
            //comparar si la division del dato1 es mayor al dato2
            int dato1 = Convert.ToInt32(txtDato1.Text);
            int dato2 = Convert.ToInt32(txtDato2.Text);
            if (dato2 != 0 && (dato1 / dato2) > dato2)
            {
                lblSalida.Text = "Es mayor";
            }
            else if (dato2 == 0) 
            {
                lblSalida.Text = "Error disión por cero";
            }
            else
            {
                lblSalida.Text = "es menor o igual";
            }
        }

        private void btCalcular_Click(object sender, EventArgs e)
        {
            switch (txtDato1.Text + txtDato2.Text)
            {
                case "AB":
                    lblSalida.Text = "AB mayuscula";
                    break;
                case "ab":
                    lblSalida.Text = "ab minuscula";
                    break;
                case "ch":
                    lblSalida.Text = "ch minuscula";
                    break;
                default:
                    lblSalida.Text = "otra cosa";
                    break;
            }
            //int dato1 = Convert.ToInt32(txtDato1.Text);
            //int dato2 = Convert.ToInt32(txtDato2.Text);

            //decimal resultado = (dato1 + dato2) / 2;

            //switch ((int)resultado)
            //{
            //    case 0:
            //        lblSalida.Text = "Libre";
            //        break;
            //    case 1:
            //        lblSalida.Text = "Libre";
            //        break;
            //    case 2:
            //        lblSalida.Text = "Libre";
            //        break;
            //    case 3:
            //        lblSalida.Text = "Libre";
            //        break;
            //    case 4:
            //        lblSalida.Text = "Regular";
            //        break;
            //    case 5:
            //        lblSalida.Text = "Regular";
            //        break;
            //    case 6:
            //        lblSalida.Text = "Regular";
            //        break;

            //    default:
            //        lblSalida.Text = "Promoción";
            //        break;
            //}
        }
    }
}
