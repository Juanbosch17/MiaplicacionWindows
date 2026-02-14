using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiaplicacionWindows
{
    public partial class Form1 : Form
    {
        // Declaracion de elementos
        TextBox txtMonto;
        Label lblResultado;
        Button btnConvertir;

      public Form1()
      {
    InitializeComponent();
    this.Text = "Conversor de Monedas";
    this.Size = new Size(350, 250);
    //cuadro para escribir el monto
    txtMonto = new TextBox();
     txtMonto.Location = new Point(50, 50);
     txtMonto.PlaceholderText = "Monto en USD";
     //  el cuadro del texto mejorado
     txtMonto.Location = new Point(30, 55);
     txtMonto.Size = new Size(270, 30);

    // bonton para calcular
     btnConvertir = new Button();
     btnConvertir.Text = "Convertir a DOP";
     btnConvertir.Location = new Point(30, 100);
     btnConvertir.Size = new Size(270, 40);
     btnConvertir.Click += (s, e) => Calcular();

     //etiquetas del resultado
     lblResultado = new Label();
     lblResultado.Text = "Resultado: $0.00";
     lblResultado.Location = new Point(30, 160);
     lblResultado.Font = new Font("Arial", 12, FontStyle.Bold);
     lblResultado.AutoSize = true;

     // se agregaran a mi ventana
     this.Controls.Add(txtMonto);
     this.Controls.Add(btnConvertir);
     this.Controls.Add(lblResultado);
    }
    private void Calcular()
        {
            if (double.TryParse(txtMonto.Text, out double usd))
            {
                double tasa = 60.50; // un ejemplo concreto
                double dop = usd * tasa;
                lblResultado.Text = $"Resultado: ${dop:N2} Pesos";
             }

                else
            {
                MessageBox.Show("De ser posible ingrese un numero valido");
             }
                    
        }
                
     }

 }
        


    
   