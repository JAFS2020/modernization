using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using School.Legacy.Data;

namespace School.Legacy
{
    public partial class Grades : Page
    {
        private const string VisitorCookie = "Visitor";

        protected DropDownList CourseList;
        protected Label Message;
        protected GridView StudentGrid;

        private readonly IGradebook _gradebook = Gradebooks.Open();

        private int CourseId
        {
            get { return int.Parse(CourseList.SelectedValue, CultureInfo.InvariantCulture); }
        }

        /// <summary>No other site can show this page in a frame and steal the clicks.</summary>
        protected override void OnInit(EventArgs e)
        {
            Response.AppendHeader("X-Frame-Options", "DENY");
            base.OnInit(e);
        }

        /// <summary>
        /// Stops forged forms. The same secret travels in a cookie and in the signed ViewState,
        /// so a form made by another person or another site does not match.
        /// </summary>
        protected override void OnPreLoad(EventArgs e)
        {
            var cookie = Request.Cookies[VisitorCookie];
            if (IsPostBack)
            {
                if (cookie == null || !Equals(ViewState[VisitorCookie], cookie.Value))
                {
                    throw new HttpException(400, "Open the page again.");
                }
            }
            else
            {
                var visitor = cookie == null ? Guid.NewGuid().ToString("N") : cookie.Value;
                ViewState[VisitorCookie] = visitor;
                Response.Cookies.Add(new HttpCookie(VisitorCookie, visitor) { HttpOnly = true, Secure = true });
            }

            base.OnPreLoad(e);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Load runs on every visit, also when a button sends the page back. Without
            // this check, the grid is filled again before Save and the changes are lost.
            if (IsPostBack)
            {
                return;
            }

            CourseList.DataSource = _gradebook.GetCourses();
            CourseList.DataBind();
            ShowStudents();
        }

        protected void CourseList_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowStudents();
        }

        protected void SaveButton_Click(object sender, EventArgs e)
        {
            var scores = new Dictionary<int, decimal>();
            foreach (GridViewRow row in StudentGrid.Rows)
            {
                var text = ((TextBox)row.FindControl("Score")).Text;
                decimal score;
                if (!decimal.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out score) || score > 20)
                {
                    Message.Text = "Scores go from 0 to 20. Nothing was saved.";
                    return;
                }

                // The keys come from the ViewState, not from the visible page.
                scores.Add((int)StudentGrid.DataKeys[row.RowIndex].Value, score);
            }

            _gradebook.Save(CourseId, scores);
            Message.Text = "Saved.";
            ShowStudents();
        }

        private void ShowStudents()
        {
            StudentGrid.DataSource = _gradebook.GetStudents(CourseId);
            StudentGrid.DataBind();
        }
    }
}
