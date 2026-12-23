<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Grades.aspx.cs" Inherits="School.Legacy.Grades" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <title>Gradebook</title>
    <link href="Styles/site.css" rel="stylesheet" />
</head>
<body>
    <form id="Form" runat="server">
        <h1>Gradebook</h1>
        <p>
            <asp:Label ID="CourseLabel" runat="server" AssociatedControlID="CourseList" Text="Course" />
            <asp:DropDownList ID="CourseList" runat="server" AutoPostBack="true"
                DataTextField="Name" DataValueField="Id" OnSelectedIndexChanged="CourseList_SelectedIndexChanged" />
        </p>
        <asp:Label ID="Message" runat="server" role="status" EnableViewState="false" />
        <asp:GridView ID="StudentGrid" runat="server" AutoGenerateColumns="false" DataKeyNames="EnrollmentId">
            <Columns>
                <asp:BoundField DataField="Student" HeaderText="Student" />
                <asp:BoundField DataField="Email" HeaderText="Email" />
                <asp:TemplateField HeaderText="Score">
                    <ItemTemplate>
                        <asp:TextBox ID="Score" runat="server" CssClass="score" MaxLength="4"
                            Text='<%# Eval("Score", "{0:0.#}") %>' ToolTip='<%# Eval("Student", "Score of {0}") %>' />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <asp:Button ID="SaveButton" runat="server" Text="Save" OnClick="SaveButton_Click" />
        <p>Average: <span id="average"></span></p>
    </form>
    <script src="Scripts/jquery.min.js"></script>
    <script src="Scripts/grades.js"></script>
</body>
</html>
