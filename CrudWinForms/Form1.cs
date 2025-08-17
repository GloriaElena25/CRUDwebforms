using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;

namespace CrudWinForms
{
    public partial class Form1 : Form
    {
        string connStr = ConfigurationManager.ConnectionStrings["conn"].ConnectionString;
        private string Nombre;
        private string email;
        

        public Form1()
        {
            InitializeComponent();
        }

        void CargarUsuarios()
        {
            using (SqlConnection cn = new SqlConnection(connStr))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Usuarios", cn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

   
        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            Nombre = txtNombre.Text;
            email = txtemail.Text;

            if (string.IsNullOrWhiteSpace(Nombre) ||
                 string.IsNullOrWhiteSpace(email) ||
                 string.IsNullOrWhiteSpace(txtSaldo.Text))
            {
                MessageBox.Show("TODOS LOS CAMPOS SON REQUERIDOS");
                return;
            }

            // Validar que saldo sea un número válido
            if (!decimal.TryParse(txtSaldo.Text, out decimal saldo))
            {
                MessageBox.Show("El saldo debe ser un número válido");
                return;
            }

            using (SqlConnection cn = new SqlConnection(connStr))
                {
                    cn.Open();
                    SqlCommand cmd;
                    if (string.IsNullOrEmpty(txtId.Text))
                        cmd = new SqlCommand("INSERT INTO Usuarios (Nombre, Email, Saldo) VALUES (@n, @e, @s)", cn);
                    else
                    {
                        cmd = new SqlCommand("UPDATE Usuarios SET Nombre=@n, Email=@e, Saldo=@s WHERE IdUsuario=@id", cn);
                        cmd.Parameters.AddWithValue("@id", txtId.Text);
                    }
                    cmd.Parameters.AddWithValue("@n", txtNombre.Text);
                    cmd.Parameters.AddWithValue("@e", txtemail.Text);
                    cmd.Parameters.AddWithValue("@s", Convert.ToDecimal(txtSaldo.Text));
                    cmd.ExecuteNonQuery();
                }
                Limpiar();
                CargarUsuarios();
        }
                       
        

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            using (SqlConnection cn = new SqlConnection(connStr))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Usuarios WHERE IdUsuario=@id", cn);
                cmd.Parameters.AddWithValue("@id", txtId.Text);
                cmd.ExecuteNonQuery();
            }
            Limpiar();
            CargarUsuarios();
        }

        void Limpiar()
        {
            txtId.Text = txtNombre.Text = txtemail.Text = txtSaldo.Text = "";
        }

        private void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtId.Text = dataGridView1.Rows[e.RowIndex].Cells["IdUsuario"].Value.ToString();
                txtNombre.Text = dataGridView1.Rows[e.RowIndex].Cells["Nombre"].Value.ToString();
                txtemail.Text = dataGridView1.Rows[e.RowIndex].Cells["Email"].Value.ToString();
                txtSaldo.Text = dataGridView1.Rows[e.RowIndex].Cells["Saldo"].Value.ToString();
            }
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            using(SqlConnection cn = new SqlConnection(connStr))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("Update Usuarios SET Nombre=@Nombre,Email=@email,Saldo=@saldo WHERE IdUsuario=@id", cn);
                cmd.Parameters.AddWithValue("@id", txtId.Text);
                cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                cmd.Parameters.AddWithValue("@email", txtemail.Text);
                cmd.Parameters.AddWithValue("@saldo", Convert.ToDecimal(txtSaldo.Text));
                cmd.ExecuteNonQuery();

                MessageBox.Show("Registro editado");
            }
            Limpiar();
            CargarUsuarios();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarUsuarios();
        }
    }
}
