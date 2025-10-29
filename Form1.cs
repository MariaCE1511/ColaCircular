using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ColaCircular
{

    public partial class Form1 : Form
    {

        private ColaCircularInt myQueue = new ColaCircularInt(5);
        public Form1()
        {
            InitializeComponent();
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            listBoxContenido.Items.Clear();
            int[] internalArray = myQueue.GetInternalArray();

            for (int i = 0; i < internalArray.Length; i++)
            {
                string displayValue;
                int value = internalArray[i];

                // Si el valor es 0 (que se establece al desencolar), lo marcamos como "vacio".
                if (value == 0)
                {
                    displayValue = "vacio";
                }
                else
                {
                    displayValue = value.ToString();
                }

                // Muestra la posición fija del arreglo.
                listBoxContenido.Items.Add($"Posición [{i}]: {displayValue}");
            }
        }

        // 3. Implementación de Validación en btnEnqueue_Click
        private void btnEnqueue_Click(object sender, EventArgs e)
        {
            // Validación de enteros
            if (!int.TryParse(txtValor.Text, out int value))
            {
                lblResultado.Text = "❌ Error: Ingrese un **número entero** válido.";
                txtValor.Clear();
                return;
            }

            try
            {
                myQueue.Enqueue(value);
                lblResultado.Text = $"✅ Éxito: '{value}' encolado.";
                txtValor.Clear();
            }
            catch (InvalidOperationException ex)
            {
                lblResultado.Text = $"❌ Error: {ex.Message}";
            }
            UpdateDisplay();
        }

        private void btnDequeue_Click(object sender, EventArgs e)
        {
            try
            {
                int dequeuedValue = myQueue.Dequeue();
                lblResultado.Text = $"📤 Éxito: '{dequeuedValue}' desencolado.";
            }
            catch (InvalidOperationException ex)
            {
                lblResultado.Text = $"❌ Error: {ex.Message}";
            }
            UpdateDisplay();
        }


        private void btnPeek_Click(object sender, EventArgs e)
        {
            try
            {
                // Consultamos un entero
                int frontValue = myQueue.Peek();
                lblResultado.Text = $"🔍 Frente (Peek): '{frontValue}' (No eliminado).";
            }
            catch (InvalidOperationException ex)
            {
                lblResultado.Text = $"❌ Error: {ex.Message}";
            }
        }
    }
}