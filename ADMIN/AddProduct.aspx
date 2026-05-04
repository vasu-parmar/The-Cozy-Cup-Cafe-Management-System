<%@ Page Title="" Language="C#" MasterPageFile="~/ADMIN/Home.master" AutoEventWireup="true" CodeFile="AddProduct.aspx.cs" Inherits="ADMIN_AddProduct" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
        .style2
        {
            width: 664px;
        }
        .style3
        {
            width: 200px;
        }
        .style4
        {
            text-align: right;
            color: #fff;
            font-size: medium;
            height: 35px;
            width: 186px;
        }
         .tbl,
    .tbl table,
    .tbl td,
    .tbl .lbl,
    .tbl .tblhead,
    .tbl input,
    .tbl select,
    .tbl textarea,
    .tbl a,
    .tbl span,
    .tbl label {
        color: black !important;
    }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <table class="tbl">
        <tr>
            <td class="tblhead">
                ADD NEW PRODUCT</td>
        </tr>
        <tr>
            <td>
                <table align="center" class="style2">
                    <tr>
                        <td class="style3">
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td class="style4">
                            &nbsp;</td>
                        <td class="lbl">
                            Category :&nbsp;
                        </td>
                        <td>
                            <asp:DropDownList ID="drpcate" runat="server" CssClass="txt" 
                                ForeColor="#006600">
                                <asp:ListItem>SELECT FOOD</asp:ListItem>
                                <asp:ListItem>Hot Coffee</asp:ListItem>
                                <asp:ListItem>Chaat & Street Style</asp:ListItem>
                                <asp:ListItem>Indian Tea Specials</asp:ListItem>
                                <asp:ListItem>Fresh Coolers & Mocktails</asp:ListItem>
                                <asp:ListItem>Bakery & Bakes</asp:ListItem>
                                <asp:ListItem>Indian Snacks & Café Bites</asp:ListItem>
                                <asp:ListItem>Healthy Corner</asp:ListItem>
                                <asp:ListItem>Cold Coffee & Shakes</asp:ListItem>
                                <asp:ListItem>Cafe Meals</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td class="style4">
                            &nbsp;</td>
                        <td class="lbl">
                            Name :&nbsp;&nbsp;
                        </td>
                        <td>
                            <asp:TextBox ID="txtname" runat="server" CssClass="txt"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td class="style4">
                            &nbsp;</td>
                        <td class="lbl">
                            Price :&nbsp;&nbsp;
                        </td>
                        <td>
                            <asp:TextBox ID="txtprice" runat="server" CssClass="txt"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td class="style4">
                            &nbsp;</td>
                        <td class="lbl">
                            Image :&nbsp;&nbsp;
                        </td>
                        <td>
                            <asp:FileUpload ID="FileUpload1" runat="server" CssClass="txt" />
                        </td>
                    </tr>
                    <tr>
                        <td class="style4">
                            &nbsp;</td>
                        <td class="lbl">
                            Detail :&nbsp; 
                        </td>
                        <td>
                            <asp:TextBox ID="txtdetail" runat="server" CssClass="txt" Height="45px" 
                                TextMode="MultiLine" Width="200px"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td class="style4">
                            &nbsp;</td>
                        <td class="lbl">
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td class="style3">
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                        <td>
                           <asp:Button ID="Button7" runat="server" CssClass="btn"
                                Text="ADD PRODUCT"
                                Height="40px"
                                Width="160px"
                                OnClick="Button7_Click" />

                        </td>
                    </tr>
                    <tr>
                        <td class="style3">
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                        <td>
                            <asp:Label ID="lblmsg" runat="server" ForeColor="Yellow"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>

