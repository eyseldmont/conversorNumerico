namespace conversorNumerico
{
    using Interfaces;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Windows.Forms;

    public partial class Form1 : Form
    {
        private List<IBaseConverter> conversores = new List<IBaseConverter>();
        private List<IOperation> operaciones = new List<IOperation>();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnEjecutar_Click(object sender, EventArgs e)
        {
          
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // CÓDIGO ORIGINAL QUE YA FUNCIONA GRACIAS AL EVENTO POST-BUILD
            string pluginsFolder = Path.Combine(Application.StartupPath, "Plugins");
            if (!Directory.Exists(pluginsFolder))
                Directory.CreateDirectory(pluginsFolder);
            foreach (var dll in Directory.GetFiles(pluginsFolder, "*.dll"))
            {
                var asm = Assembly.LoadFrom(dll);
                foreach (var tipo in asm.GetTypes())
                {
                    if (typeof(IBaseConverter).IsAssignableFrom(tipo) && !tipo.IsInterface)
                    {
                        conversores.Add((IBaseConverter)Activator.CreateInstance(tipo));
                    }
                    else if (typeof(IOperation).IsAssignableFrom(tipo) && !tipo.IsInterface)
                    {
                        operaciones.Add((IOperation)Activator.CreateInstance(tipo));
                    }
                }
            }

            // Llenar los ComboBox con los nombres
            comboBox1.Items.AddRange(conversores.Select(c => c.Name).ToArray());
            comboBox2.Items.AddRange(conversores.Select(c => c.Name).ToArray());
            comboBox3.Items.AddRange(operaciones.Select(o => o.Name).ToArray());

            // Seleccionar un valor por defecto para evitar el error de NullReference
            if (comboBox1.Items.Count > 0) comboBox1.SelectedIndex = 0;
            if (comboBox2.Items.Count > 0) comboBox2.SelectedIndex = 0;
            if (comboBox3.Items.Count > 0) comboBox3.SelectedIndex = 0;
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Validar para evitar errores si el evento se dispara antes de cargar las operaciones
            if (comboBox3.SelectedItem != null && operaciones.Count > 0)
            {
                var operacion = operaciones.First(o => o.Name == comboBox3.SelectedItem.ToString());
                // Nota: Asegúrate que el TextBox se llame 'txtNumero2'
                txtNumero2.Enabled = operacion.Arity == 2;
            }
        }

        // Dejé los métodos vacíos que no usan lógica para evitar errores de compilación
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void btnEjecutar_Click_1(object sender, EventArgs e)
        {
            // 1. VALIDACIÓN DE SELECCIONES DE COMBOBOX
            if (comboBox1.SelectedItem == null || comboBox2.SelectedItem == null || comboBox3.SelectedItem == null)
            {
                MessageBox.Show("Por favor, selecciona las opciones de Conversión y Operación.", "Error de Selección", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. BLOQUE TRY-CATCH para manejar errores de conversión (Ej: poner '2' en Binario)
            try
            {
                // Obtener los objetos de la lista mediante el nombre seleccionado
                var convEntrada = conversores.First(c => c.Name == comboBox1.SelectedItem.ToString());
                var convSalida = conversores.First(c => c.Name == comboBox2.SelectedItem.ToString());
                var operacion = operaciones.First(o => o.Name == comboBox3.SelectedItem.ToString());

                // Conversión del primer valor
                // Nota: Asegúrate que el TextBox se llame 'txtNumero1'
                double num1 = convEntrada.ToDecimal(txtNumero1.Text);
                double num2 = 0;

                // Si la operación es binaria (Arity == 2), convertir el segundo valor
                if (operacion.Arity == 2)
                {
                    // Nota: Asegúrate que el TextBox se llame 'txtNumero2'
                    num2 = convEntrada.ToDecimal(txtNumero2.Text);
                }

                // Ejecutar la operación
                double resultado = (operacion.Arity == 1)
                    ? operacion.Operate(num1)
                    : operacion.Operate(num1, num2);

                // Conversión del resultado a la base de salida y mostrar en la etiqueta
                // CORRECCIÓN: Usamos 'label2.Text' si esa es la etiqueta de resultado en tu interfaz
                lblResultado.Text = convSalida.FromDecimal(resultado);
            }
            catch (FormatException ex)
            {
                // Error común si se introduce un valor inválido para la base (ej: 'A' en Binario)
                MessageBox.Show("Error de formato: El valor ingresado no es válido para la base de conversión seleccionada.", "Error de Conversión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // Cualquier otro error, como un error en la DLL del plugin
                MessageBox.Show($"Ocurrió un error inesperado al calcular: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}