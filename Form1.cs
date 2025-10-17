using Microsoft.VisualBasic;

namespace Listas
{
    public partial class Form1 : Form
    {

        #region "Mis funciones"

        private void AddElement(ListBox list, string element)
        {
            list.Items.Add(element);
        }
        private void DeleteElement(ListBox list)
        {
            if (list.SelectedItem != null)
            {
                list.Items.Remove(list.SelectedItem);
            }
            else
            {
                MessageBox.Show("Primero selecciona un elemento para eliminarlo.");
            }
        }
        #endregion
        private void Clear(ListBox list)
        {
            list.Items.Clear();
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string elemento = Interaction.InputBox("Escribe el contenido de tu elemento", "Entrada de Elemento", "Escribe aquí...");
            this.AddElement(Lst1, elemento);
        }

        private void BtnEliminar1_Click(object sender, EventArgs e)
        {
            this.DeleteElement(Lst1);
        }

        private void BtnBorrar1_Click(object sender, EventArgs e)
        {
            this.Clear(Lst1);
        }

        private void Lst2_ControlAdded(object sender, ControlEventArgs e)
        {
            MessageBox.Show("Added");
        }

        private void BtnAgregar2_Click(object sender, EventArgs e)
        {
            string elemento = Interaction.InputBox("Escribe el contenido de tu elemento", "Entrada de Elemento", "Escribe aquí...");
            this.AddElement(Lst2, elemento);
            Lst2.Sorted = true;
        }

        private void BtnEliminar2_Click(object sender, EventArgs e)
        {
            this.DeleteElement(Lst2);
        }

        private void BtnBorrar2_Click(object sender, EventArgs e)
        {
            this.Clear(Lst2);
        }

        private void button1_Click(object sender, EventArgs e)
        {

            //Transfer from lst2 to lst1 

            if (Lst2.SelectedItem != null)
            {
                this.AddElement(Lst1, Lst2.SelectedItem.ToString());
                this.DeleteElement(Lst2);

            }
            else
            {
                MessageBox.Show("Deja la palomeria");
            }

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            //Transfer from lst2 to lst1 

            if (Lst1.SelectedItem != null)
            {
                this.AddElement(Lst2, Lst1.SelectedItem.ToString());
                this.DeleteElement(Lst1);
            }
            else
            {
                MessageBox.Show("Deja la palomeria");
            }

    }
    }
}
