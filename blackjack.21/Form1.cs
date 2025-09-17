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

namespace blackjack._21
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            
        }
        Random rnd = new Random();
        
        int total = 0;

        private int num1, num2, num3;

        //cmbDificultad.Items.Add("FACIL"); 
        //cmbDificultad.Items.Add("MEDIA"); 
        //cmbDificultad.Items.Add("DIFICIL");
        string dificultad = string.cmbDificultad(cmbDificultad.SelectedItem.ToString());

            switch (dificultad)
            {
                case == "FACIL":
                    num1 = rnd.Next(1, 7); 
                    num2 = rnd.Next(1, 7);
                    num3 = rnd.Next(1, 7);
                    break;

                case == "DIFICIL":
                    num1 = rnd.Next(1, 11);
                    num2 = rnd.Next(1, 11);
                    num3 = rnd.Next(1, 11);
                    break;

                default:
                    num1 = rnd.Next(1, 7); 
                    num2 = rnd.Next(1, 7);
                    num3 = rnd.Next(1, 11); 
                    break;
            }
        

        private void btnComenzarJuego_Click(object sender, EventArgs e)
        {
            total = 0;
            label8.Text = "";
            num1 = rnd.Next(1, 6);
            num2 = rnd.Next(1, 11);
            num3 = rnd.Next(1, 11);

            label1.Text = num1.ToString();
            label2.Text = num2.ToString();
            label3.Text = num3.ToString();

            label4.Text = "Total: " + total.ToString();
        }
        private void GenerarNumeros()
        {

            num1 = rnd.Next(1, 11);
            num2 = rnd.Next(1, 11);
            num3 = rnd.Next(1, 11);

            label1.Text = num1.ToString();
            label2.Text = num2.ToString();
            label3.Text = num3.ToString();

        }

        private void VerificarJuego()
        { 
            if (total == 21)
            {
                //label8.Show("¡Ganaste!");
                label8.Text = "!Ganaste, hiciste 21!";
                label8.Refresh();
            }
            else if (total > 21)
            {
                // label8.Show("Te pasaste, perdiste.");
                label8.Text = "Te pasaste, perdiste.";
                label8.Refresh();
            }
        }

        private void btnOpcion1_Click(object sender, EventArgs e)
        {
            total += num1;
            label4.Text = "Total: " + total.ToString();
            VerificarJuego();
            GenerarNumeros();
        }

        private void btnOpcion2_Click(object sender, EventArgs e)
        {
            total += num2;
            label4.Text = "Total: " + total.ToString();
            VerificarJuego();
            GenerarNumeros();
        }
        private void btnOpcion3_Click(object sender, EventArgs e)
        {
            total += num3;
            label4.Text = "Total: " + total.ToString();
            VerificarJuego();
            if (total < 21) GenerarNumeros();
        }




        //private void btnReiniciar_Click(object sender, EventArgs e)
        //{
        //    total = 0;

        //    label4.Text = "Total: " + total.ToString();
        //}
    }
}
