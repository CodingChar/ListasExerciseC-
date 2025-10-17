namespace Listas
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Lst1 = new ListBox();
            Lst2 = new ListBox();
            label1 = new Label();
            label2 = new Label();
            BtnEliminar1 = new Button();
            BtnAgregar1 = new Button();
            BtnBorrar1 = new Button();
            BtnBorrar2 = new Button();
            BtnAgregar2 = new Button();
            BtnEliminar2 = new Button();
            BtnTransfer2 = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // Lst1
            // 
            Lst1.FormattingEnabled = true;
            Lst1.ItemHeight = 15;
            Lst1.Location = new Point(14, 65);
            Lst1.Name = "Lst1";
            Lst1.Size = new Size(211, 199);
            Lst1.TabIndex = 0;
            // 
            // Lst2
            // 
            Lst2.FormattingEnabled = true;
            Lst2.ItemHeight = 15;
            Lst2.Location = new Point(359, 65);
            Lst2.Name = "Lst2";
            Lst2.Size = new Size(211, 199);
            Lst2.TabIndex = 1;
            Lst2.SelectedIndexChanged += listBox2_SelectedIndexChanged;
            Lst2.ControlAdded += Lst2_ControlAdded;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 14.25F, FontStyle.Bold);
            label1.Location = new Point(14, 27);
            label1.Name = "label1";
            label1.Size = new Size(187, 23);
            label1.TabIndex = 2;
            label1.Text = "Lista No Ordenada";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 14.25F, FontStyle.Bold);
            label2.Location = new Point(359, 27);
            label2.Name = "label2";
            label2.Size = new Size(154, 23);
            label2.TabIndex = 3;
            label2.Text = "Lista Ordenada";
            label2.Click += label2_Click;
            // 
            // BtnEliminar1
            // 
            BtnEliminar1.Location = new Point(38, 308);
            BtnEliminar1.Name = "BtnEliminar1";
            BtnEliminar1.Size = new Size(187, 23);
            BtnEliminar1.TabIndex = 4;
            BtnEliminar1.Text = "Eliminar Elemento";
            BtnEliminar1.UseVisualStyleBackColor = true;
            BtnEliminar1.Click += BtnEliminar1_Click;
            // 
            // BtnAgregar1
            // 
            BtnAgregar1.Location = new Point(38, 279);
            BtnAgregar1.Name = "BtnAgregar1";
            BtnAgregar1.Size = new Size(187, 23);
            BtnAgregar1.TabIndex = 5;
            BtnAgregar1.Text = "Agregar Elemento";
            BtnAgregar1.UseVisualStyleBackColor = true;
            BtnAgregar1.Click += button2_Click;
            // 
            // BtnBorrar1
            // 
            BtnBorrar1.Location = new Point(38, 337);
            BtnBorrar1.Name = "BtnBorrar1";
            BtnBorrar1.Size = new Size(187, 23);
            BtnBorrar1.TabIndex = 6;
            BtnBorrar1.Text = "Borrar Lista";
            BtnBorrar1.UseVisualStyleBackColor = true;
            BtnBorrar1.Click += BtnBorrar1_Click;
            // 
            // BtnBorrar2
            // 
            BtnBorrar2.Location = new Point(359, 337);
            BtnBorrar2.Name = "BtnBorrar2";
            BtnBorrar2.Size = new Size(187, 23);
            BtnBorrar2.TabIndex = 9;
            BtnBorrar2.Text = "Borrar Lista";
            BtnBorrar2.UseVisualStyleBackColor = true;
            BtnBorrar2.Click += BtnBorrar2_Click;
            // 
            // BtnAgregar2
            // 
            BtnAgregar2.Location = new Point(359, 279);
            BtnAgregar2.Name = "BtnAgregar2";
            BtnAgregar2.Size = new Size(187, 23);
            BtnAgregar2.TabIndex = 8;
            BtnAgregar2.Text = "Agregar Elemento";
            BtnAgregar2.UseVisualStyleBackColor = true;
            BtnAgregar2.Click += BtnAgregar2_Click;
            // 
            // BtnEliminar2
            // 
            BtnEliminar2.Location = new Point(359, 308);
            BtnEliminar2.Name = "BtnEliminar2";
            BtnEliminar2.Size = new Size(187, 23);
            BtnEliminar2.TabIndex = 7;
            BtnEliminar2.Text = "Eliminar Elemento";
            BtnEliminar2.UseVisualStyleBackColor = true;
            BtnEliminar2.Click += BtnEliminar2_Click;
            // 
            // BtnTransfer2
            // 
            BtnTransfer2.Location = new Point(257, 104);
            BtnTransfer2.Name = "BtnTransfer2";
            BtnTransfer2.Size = new Size(75, 23);
            BtnTransfer2.TabIndex = 10;
            BtnTransfer2.Text = "<<<";
            BtnTransfer2.UseVisualStyleBackColor = true;
            BtnTransfer2.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(257, 142);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 11;
            button2.Text = ">>>";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(588, 376);
            Controls.Add(button2);
            Controls.Add(BtnTransfer2);
            Controls.Add(BtnBorrar2);
            Controls.Add(BtnAgregar2);
            Controls.Add(BtnEliminar2);
            Controls.Add(BtnBorrar1);
            Controls.Add(BtnAgregar1);
            Controls.Add(BtnEliminar1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Lst2);
            Controls.Add(Lst1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox Lst1;
        private ListBox Lst2;
        private Label label1;
        private Label label2;
        private Button BtnEliminar1;
        private Button BtnAgregar1;
        private Button BtnBorrar1;
        private Button BtnBorrar2;
        private Button BtnAgregar2;
        private Button BtnEliminar2;
        private Button BtnTransfer2;
        private Button button2;
    }
}
