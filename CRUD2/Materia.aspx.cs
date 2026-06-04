using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CRUD2
{
    public partial class Materia : System.Web.UI.Page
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
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TextBox1.Text) || string.IsNullOrWhiteSpace(TextBox2.Text) ||
               string.IsNullOrWhiteSpace(TextBox3.Text) || string.IsNullOrWhiteSpace(TextBox4.Text))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Por favor, complete todos los campos del formulario.')", true);
                return;
            }
            try
            {
                cn.Open();
                SqlCommand da = new SqlCommand("insert into Materia values('" + TextBox1.Text.Trim() + "','" + TextBox2.Text.Trim() + "', '" + TextBox3.Text.Trim() + "', '" + TextBox4.Text.Trim() + "')", cn);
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
            SqlDataAdapter da = new SqlDataAdapter("delete from Materia where CodigoMateria=" + TextBox1.Text, cn);
            DataSet ds = new DataSet();
            da.Fill(ds);
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Registro Eliminado')", true);
        }

        protected void Button6_Click(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter("select * from Materia", cn);
            DataSet ds = new DataSet();
            da.Fill(ds);
            GridView1.DataSource = ds.Tables[0];
            GridView1.DataBind();
        }

        protected void Button1_Click(object sender, EventArgs e)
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
                SqlCommand cmd = new SqlCommand("select * from Materia where CodigoMateria=" + TextBox1.Text.Trim(), cn);
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    TextBox2.Text = dr.GetValue(1).ToString();
                    TextBox3.Text = dr.GetValue(2).ToString();
                    TextBox4.Text = dr.GetValue(3).ToString();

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
              string.IsNullOrWhiteSpace(TextBox3.Text) || string.IsNullOrWhiteSpace(TextBox4.Text))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Por favor, complete todos los campos para actualizar el registro.')", true);
                return;
            }
            try
            {
                SqlDataAdapter da = new SqlDataAdapter("UPDATE Materia SET " + "NombreMateria = '" + TextBox2.Text.Trim() + "', " + "UV = '" + TextBox3.Text.Trim() + "', " + "Prerequisitos = '" + TextBox4.Text.Trim() + "' " + "WHERE CodigoMateria = '" + TextBox1.Text.Trim() + "'", cn);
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