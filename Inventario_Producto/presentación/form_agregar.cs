using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Inventario_Producto.Models;

namespace Inventario_Producto.presentación
{
    public partial class form_agregar : Form
    {
        public int? id;
        Productos Productos = null;
        public form_agregar (int? id = null)
        {
            InitializeComponent();

            this.id = id;
            if (id != null) 
              CargarDatos();
            

        }

        private void CargarDatos ()
        {
            using (Entity_FrameworkEntities db = new Entity_FrameworkEntities())
            {
                Productos = db.Productos.Find(id);
                txtbox_NombreProducto.Text = Productos.Nombre_Pruducto;
                txtbox_precio.Text = Productos.Precio.ToString();
                txtbox_Stock.Text = Productos.Stock.ToString();
            }

        }


        private void button1_Click(object sender, EventArgs e)
        {
            using (Entity_FrameworkEntities db = new Entity_FrameworkEntities ())
            {
                Productos producto = new Productos();
                producto.Nombre_Pruducto = txtbox_NombreProducto.Text;
                producto.id_producto = Convert.ToInt32(txt_box_IDproducto.Text);
                producto.Precio = Convert.ToDecimal(txtbox_precio.Text);
                producto.Stock = Convert.ToInt32(txtbox_Stock.Text);

                db.Productos.Add(producto);
                db.SaveChanges();

                this.Close();



            }
        }
    }
}
