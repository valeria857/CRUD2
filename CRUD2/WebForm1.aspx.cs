using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;

namespace CRUD2
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        SqlConnection cn = new SqlConnection("Data Source=DESKTOP-GLJR0B3\\SQLEXPRESS; Initial Catalog=Sport; User ID=sa; Password=12345");
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            TextBox1.Text = "";
            TextBox2.Text = "";
            TextBox3.Text = "";
            TextBox4.Text = "";
            TextBox5.Text = "";
            TextBox6.Text = "";
            TextBox7.Text = "";
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TextBox1.Text) || string.IsNullOrWhiteSpace(TextBox2.Text) ||
               string.IsNullOrWhiteSpace(TextBox3.Text) || string.IsNullOrWhiteSpace(TextBox4.Text) ||
               string.IsNullOrWhiteSpace(TextBox5.Text) || string.IsNullOrWhiteSpace(TextBox6.Text) ||
               string.IsNullOrWhiteSpace(TextBox7.Text))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Por favor, complete todos los campos del formulario.')", true);
                return;
            }
            try
            {
                cn.Open();
                SqlCommand da = new SqlCommand("insert into Alumno values('" + TextBox1.Text.Trim() + "','" + TextBox2.Text.Trim() + "', '" + TextBox3.Text.Trim() + "', '" + TextBox4.Text.Trim() + "', '" + TextBox5.Text.Trim() + "', '" + TextBox6.Text.Trim() + "', '" + TextBox7.Text.Trim() + "')", cn);
                da.ExecuteNonQuery();
                cn.Close();
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Guardado con exito')", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Error al guardar')", true);
            }
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter("delete from Alumno where CodigoAlumno=" + TextBox1.Text, cn);
            DataSet ds = new DataSet();
            da.Fill(ds);
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Registro Eliminado')", true);
        }

        protected void Button6_Click(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter("select * from Alumno", cn);
            DataSet ds = new DataSet();
            da.Fill(ds);
            GridView1.DataSource = ds.Tables[0];
            GridView1.DataBind();
        }

        protected void Button8_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TextBox1.Text))
            {
                Label1.Text = "Ingrese un Codigo para buscar";
                return;
            }

            bool temp = false;
            try
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("select * from Alumno where CodigoAlumno=" + TextBox1.Text.Trim(), cn);
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    TextBox2.Text = dr.GetValue(1).ToString();
                    TextBox3.Text = dr.GetValue(2).ToString();
                    TextBox4.Text = dr.GetValue(3).ToString();
                    TextBox5.Text = dr.GetValue(4).ToString();
                    TextBox6.Text = dr.GetValue(5).ToString();
                    TextBox7.Text = dr.GetValue(6).ToString();

                    temp = true;
                }

                if (temp == false)
                {
                    Label1.Text = "Register not found";
                }
                else
                {
                    Label1.Text = "Registro encontrado";
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Error en la busqueda')", true);
            }
            finally
            {
                cn.Close();
            }
        }

        protected void Button7_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TextBox1.Text) || string.IsNullOrWhiteSpace(TextBox2.Text) ||
              string.IsNullOrWhiteSpace(TextBox3.Text) || string.IsNullOrWhiteSpace(TextBox4.Text) ||
              string.IsNullOrWhiteSpace(TextBox5.Text) || string.IsNullOrWhiteSpace(TextBox6.Text) ||
              string.IsNullOrWhiteSpace(TextBox7.Text))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Por favor, complete todos los campos para actualizar el registro.')", true);
                return;
            }
            try
            {
                SqlDataAdapter da = new SqlDataAdapter("UPDATE Alumno SET " + "PrimerNombre = '" + TextBox2.Text.Trim() + "', " + "SegundoNombre = '" + TextBox3.Text.Trim() + "', " + "PrimerApellido = '" + TextBox4.Text.Trim() + "', " + "SegundoApellido = '" + TextBox5.Text.Trim() + "', " + "Edad = '" + TextBox6.Text.Trim() + "', " + "Direccion = '" + TextBox7.Text.Trim() + "' " + "WHERE CodigoAlumno = '" + TextBox1.Text.Trim() + "'", cn);
                DataSet ds = new DataSet();
                da.Fill(ds);
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Registro Modificado de manera exitosa')", true);
            }
            catch (Exception ex)
            {
                string mensajeError = ex.Message.Replace("'", "").Replace("\n", " ").Replace("\r", " ");
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Error real: " + mensajeError + "')", true);
            }
        }
    }
}