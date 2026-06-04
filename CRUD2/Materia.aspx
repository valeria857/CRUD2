<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Materia.aspx.cs" Inherits="CRUD2.Materia" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <meta name="viewport" content="width=device-width, initial-scale=1.0"/>
    <title>Materia</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body>
    
    <form id="form1" runat="server">
        <div class="container text-center my-4" style="max-width: 650px;">
            
            <h1 class="mb-4">Materia</h1>
            
            <table class="table table-borderless align-middle text-start">
                <tr>
                    <td style="width: 30%;" class="fw-bold">Codigo Materia</td>
                    <td style="width: 5%;">:</td>
                    <td>
                        <div class="input-group">
                            <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control"></asp:TextBox>
                            <asp:Button ID="Button1" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="Button1_Click" />
                        </div>
                        <asp:Label ID="Label1" runat="server" Text="Label" class="form-text d-block mt-1"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="fw-bold">Nombre Materia</td>
                    <td>:</td>
                    <td>
                        <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="fw-bold">UV</td>
                    <td>:</td>
                    <td>
                        <asp:TextBox ID="TextBox3" runat="server" CssClass="form-control"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="fw-bold">Prerequisitos</td>
                    <td>:</td>
                    <td>
                        <asp:TextBox ID="TextBox4" runat="server" CssClass="form-control"></asp:TextBox>
                    </td>
                </tr>
            </table>
   
            <div class="my-4 d-flex justify-content-center gap-2">
                <asp:Button ID="Button2" runat="server" OnClick="Button2_Click" Text="New" CssClass="btn btn-secondary" />
                <asp:Button ID="Button3" runat="server" OnClick="Button3_Click" Text="Save" CssClass="btn btn-success" />
                <asp:Button ID="Button7" runat="server" Text="Update" OnClick="Button7_Click" CssClass="btn btn-warning" />
                <asp:Button ID="Button5" runat="server" OnClick="Button5_Click" Text="Delete" CssClass="btn btn-danger" />
                <asp:Button ID="Button6" runat="server" OnClick="Button6_Click" Text="Show" CssClass="btn btn-info text-white" />
            </div>
            
            <div class="mt-4">
                <asp:GridView ID="GridView1" runat="server" CssClass="table table-striped table-bordered text-center align-middle" GridLines="None">
                </asp:GridView>
            </div>

       </div>
    </form>

</body>
</html>
