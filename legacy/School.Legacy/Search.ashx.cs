using System;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using School.Legacy.Data;

namespace School.Legacy
{
    /// <summary>Answers the AJAX search. JSON leaves the server through a serializer, never by joining text.</summary>
    public class Search : IHttpHandler
    {
        private const int MaxResults = 10;

        public bool IsReusable
        {
            get { return false; }
        }

        public void ProcessRequest(HttpContext context)
        {
            int courseId;
            var text = context.Request.QueryString["text"] ?? "";
            context.Response.ContentType = "application/json";
            context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            if (!int.TryParse(context.Request.QueryString["course"], NumberStyles.None, CultureInfo.InvariantCulture, out courseId) || text.Length > 50)
            {
                context.Response.StatusCode = 400;
                context.Response.Write("[]");
                return;
            }

            var found = Gradebooks.Open().GetStudents(courseId)
                .Where(row => row.Student.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0)
                .Take(MaxResults)
                .Select(row => new { id = row.EnrollmentId, student = row.Student });
            context.Response.Write(new JavaScriptSerializer().Serialize(found));
        }
    }
}
