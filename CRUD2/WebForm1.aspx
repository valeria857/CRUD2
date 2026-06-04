<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="CRUD2.WebForm1" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <meta name="viewport" content="width=device-width, initial-scale=1.0"/>
    <title>Alumno</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body>
    
    <form id="form1" runat="server">
        <div class="container text-center my-4" style="max-width: 650px;">
            
            <h1 class="mb-4">ALUMNO</h1>
            
            <table class="table table-borderless align-middle text-start">
                <tr>
                    <td style="width: 30%;" class="fw-bold">Codigo Alumno</td>
                    <td style="width: 5%;">:</td>
                    <td>
                        <div class="input-group">
                            <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control"></asp:TextBox>
                            <asp:Button ID="Button8" runat="server" OnClick="Button8_Click" Text="Search" CssClass="btn btn-primary" />
                        </div>
                        <asp:Label ID="Label1" runat="server" Text="Label" class="form-text d-block mt-1"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="fw-bold">Primer Nombre</td>
                    <td>:</td>
                    <td>
                        <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="fw-bold">Segundo Nombre</td>
                    <td>:</td>
                    <td>
                        <asp:TextBox ID="TextBox3" runat="server" CssClass="form-control"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="fw-bold">Primer Apellido</td>
                    <td>:</td>
                    <td>
                        <asp:TextBox ID="TextBox4" runat="server" CssClass="form-control"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="fw-bold">Segundo Apellido</td>
                    <td>:</td>
                    <td>
                        <asp:TextBox ID="TextBox5" runat="server" CssClass="form-control"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="fw-bold">Edad</td>
                    <td>:</td>
                    <td>
                        <asp:TextBox ID="TextBox6" runat="server" CssClass="form-control"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="fw-bold">Dirección</td>
                    <td>:</td>
                    <td>
                        <asp:TextBox ID="TextBox7" runat="server" CssClass="form-control"></asp:TextBox>
                    </td>
                </tr>
            </table>
   
            <div class="my-4 d-flex justify-content-center gap-2">
                <asp:Button ID="Button2" runat="server" OnClick="Button2_Click" Text="New" CssClass="btn btn-secondary" />
                <asp:Button ID="Button3" runat="server" OnClick="Button3_Click" Text="Save" CssClass="btn btn-success" />
                <asp:Button ID="Button7" runat="server" OnClick="Button7_Click" Text="Update" CssClass="btn btn-warning" />
                <asp:Button ID="Button5" runat="server" OnClick="Button5_Click" Text="Delete" CssClass="btn btn-danger" />
                <asp:Button ID="Button6" runat="server" OnClick="Button6_Click" Text="Show" CssClass="btn btn-info text-white" />
            </div>
            
           <div class="mt-4 d-flex justify-content-center">
                <div class="table-responsive w-100">
                     <asp:GridView ID="GridView1" runat="server" CssClass="table table-striped table-bordered text-center align-middle" GridLines="None">
                     </asp:GridView>
                </div>
          </div>

       </div>
    </form>

</body>
</html>
