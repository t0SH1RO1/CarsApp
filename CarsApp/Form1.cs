using CarsApp.Data;
using CarsApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CarsApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            LoadRefs();
            LoadCars();
        }       

        private void LoadRefs()
        {
            using var db = new AppDbContext();
            cbBrand.DataSource = db.Brands.ToList();
            cbBrand.DisplayMember = "Name";
            cbBrand.ValueMember = "Id";

            cbColor.DataSource = db.Colors.ToList();
            cbColor.DisplayMember = "Name";
            cbColor.ValueMember = "Id";
        }

        private void LoadCars()
        {
            using var db = new AppDbContext();
            grid.DataSource = db.Cars
                .Include(c => c.Brand)
                .Include(c => c.Color)
                .Select(c => new { c.Id, c.Model, c.Year, Brand = c.Brand!.Name, Color = c.Color!.Name })
                .ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using var db = new AppDbContext();
                var car = new Car
                {
                    Model = txtModel.Text,
                    Year = int.Parse(txtYear.Text),
                    BrandId = (int)cbBrand.SelectedValue,
                    ColorId = (int)cbColor.SelectedValue
                };
                db.Cars.Add(car);
                db.SaveChanges();
                MessageBox.Show($"Car added with Id={car.Id}");
                LoadCars();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (grid.SelectedRows.Count == 0) return;
            int id = (int)grid.SelectedRows[0].Cells["Id"].Value;

            using var db = new AppDbContext();
            var car = db.Cars.Find(id);
            if (car != null)
            {
                db.Cars.Remove(car);
                db.SaveChanges();
            }
            LoadCars();
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            using var db = new AppDbContext();
            int brand = (int)cbBrand.SelectedValue;

            grid.DataSource = db.Cars
                .Include(c => c.Brand)
                .Include(c => c.Color)
                .Where(c => c.BrandId == brand)
                .Select(c => new { c.Id, c.Model, c.Year, Brand = c.Brand!.Name, Color = c.Color!.Name })
                .ToList();
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            LoadCars();
        }
    }
}

