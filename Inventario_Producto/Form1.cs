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

namespace Inventario_Producto
{
    public partial class Form1 : Form
    {
        //public int?
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            refrescar();
        }

        #region HELPER
       private void refrescar()
        {
            using (Entity_FrameworkEntities db = new Entity_FrameworkEntities())

            {
                var primera = from d in db.Productos
                              select d;
                dataGridView1.DataSource = primera.ToList();
            }
        }

        public int? GetId()
        {
            try {
                return int.Parse(dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[0].Value.ToString());
            }

            catch {
                return null;

                    }
           
        }
        #endregion

        private void button1_Click(object sender, EventArgs e)
        {
            presentación.form_agregar formulario_agregar = new presentación.form_agregar();  
            formulario_agregar.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int? id = GetId();
            if (id == null) {

                presentación.form_agregar form_Agregar = new presentación.form_agregar();
                form_Agregar.Show();
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {


            int? id = GetId();
            if (id == null)
            {

                using (Entity_FrameworkEntities db = new Entity_FrameworkEntities ())
                {
                    Productos productos = db.Productos.Find(id);
                    db.Productos.Remove (productos); 

                    db.SaveChanges();

                }
                refrescar();
            }
            
        }
    }
}
