using CarsApp.Models;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace CarsApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView grid;
        private TextBox txtModel;
        private TextBox txtYear;
        private ComboBox cbBrand;
        private ComboBox cbColor;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnFilter;
        private Button btnShowAll;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            grid = new DataGridView();
            txtModel = new TextBox();
            txtYear = new TextBox();
            cbBrand = new ComboBox();
            cbColor = new ComboBox();
            btnAdd = new Button();
            btnDelete = new Button();
            btnFilter = new Button();
            btnShowAll = new Button();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            SuspendLayout();
            // 
            // grid
            // 
            grid.Location = new Point(10, 120);
            grid.Name = "grid";
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.Size = new Size(460, 250);
            grid.TabIndex = 0;
            // 
            // txtModel
            // 
            txtModel.Location = new Point(250, 45);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(140, 23);
            txtModel.TabIndex = 1;
            // 
            // txtYear
            // 
            txtYear.Location = new Point(410, 45);
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(60, 23);
            txtYear.TabIndex = 2;
            // 
            // cbBrand
            // 
            cbBrand.DropDownStyle = ComboBoxStyle.DropDownList;
            cbBrand.Location = new Point(12, 45);
            cbBrand.Name = "cbBrand";
            cbBrand.Size = new Size(100, 23);
            cbBrand.TabIndex = 3;
            // 
            // cbColor
            // 
            cbColor.DropDownStyle = ComboBoxStyle.DropDownList;
            cbColor.Location = new Point(131, 45);
            cbColor.Name = "cbColor";
            cbColor.Size = new Size(100, 23);
            cbColor.TabIndex = 4;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(10, 74);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(60, 25);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "Add";
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(76, 74);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(60, 25);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "Delete";
            btnDelete.Click += btnDelete_Click;
            // 
            // btnFilter
            // 
            btnFilter.Location = new Point(142, 74);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(100, 25);
            btnFilter.TabIndex = 7;
            btnFilter.Text = "Filter by Brand";
            btnFilter.Click += btnFilter_Click;
            // 
            // btnShowAll
            // 
            btnShowAll.Location = new Point(250, 74);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(80, 25);
            btnShowAll.TabIndex = 8;
            btnShowAll.Text = "Show All";
            btnShowAll.Click += btnShowAll_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(250, 18);
            label1.Name = "label1";
            label1.Size = new Size(44, 15);
            label1.TabIndex = 9;
            label1.Text = "Model:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(410, 18);
            label2.Name = "label2";
            label2.Size = new Size(32, 15);
            label2.TabIndex = 10;
            label2.Text = "Year:";
            // 
            // Form1
            // 
            ClientSize = new Size(500, 400);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(grid);
            Controls.Add(txtModel);
            Controls.Add(txtYear);
            Controls.Add(cbBrand);
            Controls.Add(cbColor);
            Controls.Add(btnAdd);
            Controls.Add(btnDelete);
            Controls.Add(btnFilter);
            Controls.Add(btnShowAll);
            Name = "Form1";
            Text = "Cars App";
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        private Label label1;
        private Label label2;
    }
}
