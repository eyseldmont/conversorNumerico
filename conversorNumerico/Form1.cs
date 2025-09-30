namespace conversorNumerico
{
    using Interfaces; // Aquí es donde están definidas las interfaces IBaseConverter y IOperation
    using System;
    using System.Collections.Generic;
    using System.Drawing;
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
            var convEntrada = conversores.First(c => c.Name == comboBox1.SelectedItem.ToString());
            var convSalida = conversores.First(c => c.Name == comboBox2.SelectedItem.ToString());
            var operacion = operaciones.First(o => o.Name == comboBox3.SelectedItem.ToString());

            double num1 = convEntrada.ToDecimal(txtNumero1.Text);
            double num2 = 0;

            if (operacion.Arity == 2)
                num2 = convEntrada.ToDecimal(txtNumero2.Text);

            double resultado = (operacion.Arity == 1)
                ? operacion.Operate(num1)
                : operacion.Operate(num1, num2);

            lblResultado.Text = convSalida.FromDecimal(resultado);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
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
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            var operacion = operaciones.First(o => o.Name == comboBox3.SelectedItem.ToString());
            txtNumero2.Enabled = operacion.Arity == 2;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }
    }
}
