<%@ Page Title="Практическая работа №1" Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="WebFormsDemo._Default" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Практическая работа №1 — Web Forms</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>

        <h2>Часть 2. Форма с приветствием</h2>

        <asp:TextBox ID="txtName" runat="server" placeholder="Ваше имя" />
        <asp:Button ID="btnOk" runat="server" Text="Поздороваться" OnClick="btnOk_Click" />
        <asp:Button ID="btnClear" runat="server" Text="Очистить" OnClick="btnClear_Click" />
        <br />
        <asp:Label ID="lblResult" runat="server" />

        <hr />

        <h2>Часть 3. Жизненный цикл и ViewState</h2>

        <asp:Literal ID="litLog" runat="server" />

        <br /><br />
        <asp:GridView ID="gvDemo" runat="server" AutoGenerateColumns="true" />

        <hr />

        <h2>Часть 4. Мини-калькулятор (шаг 10)</h2>

        <asp:TextBox ID="txtA" runat="server" placeholder="Число A" />
        <asp:DropDownList ID="ddlOp" runat="server">
            <asp:ListItem Text="+" Value="+" />
            <asp:ListItem Text="-" Value="-" />
            <asp:ListItem Text="*" Value="*" />
            <asp:ListItem Text="/" Value="/" />
        </asp:DropDownList>
        <asp:TextBox ID="txtB" runat="server" placeholder="Число B" />
        <asp:Button ID="btnCalc" runat="server" Text="Вычислить" OnClick="btnCalc_Click" />
        <br />
        <asp:Label ID="lblCalcResult" runat="server" />

    </div>
    </form>
</body>
</html>
