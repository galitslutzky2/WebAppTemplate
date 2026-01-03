<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="WebAppTemplate.Login" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <h1> טופס התחברות </h1>
 <form method="post">
     <input type="text"  name="username" placeholder="username" />
     <input type="password" name="password" placeholder="password" />
     <input type="submit" name="submit" value="ok" />
 </form>
    <h1> <%=msg %></h1>
</asp:Content>
