using System;
using System.IO;
using System.Net;
using System.Threading;
using System.Web;
using System.Web.Hosting;

namespace School.Legacy.Host
{
    internal static class Program
    {
        private static void Main(string[] args)
        {
            var root = Path.GetFullPath(args.Length > 0 ? args[0] : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ".."));
            var port = args.Length > 1 ? args[1] : "8099";
            var pages = (PageHost)ApplicationHost.CreateApplicationHost(typeof(PageHost), "/", root + Path.DirectorySeparatorChar);

            // Only this computer can reach it.
            pages.Start("http://localhost:" + port + "/");
            Console.WriteLine("Gradebook: http://localhost:" + port + "/Grades.aspx");
            Thread.Sleep(Timeout.Infinite);
        }
    }

    /// <summary>Lives in the domain of the web application and hands each request to ASP.NET.</summary>
    public class PageHost : MarshalByRefObject
    {
        private readonly HttpListener _listener = new HttpListener();

        public void Start(string address)
        {
            _listener.Prefixes.Add(address);
            _listener.Start();
            new Thread(Listen) { IsBackground = true }.Start();
        }

        /// <summary>Null means that the host never expires.</summary>
        public override object InitializeLifetimeService()
        {
            return null;
        }

        private void Listen()
        {
            while (true)
            {
                var context = _listener.GetContext();
                ThreadPool.QueueUserWorkItem(_ => HttpRuntime.ProcessRequest(new ListenerRequest(context)));
            }
        }
    }

    /// <summary>Translates between HttpListener and ASP.NET.</summary>
    internal class ListenerRequest : SimpleWorkerRequest
    {
        private readonly HttpListenerContext _context;
        private readonly byte[] _body;

        public ListenerRequest(HttpListenerContext context)
            : base(context.Request.Url.AbsolutePath.TrimStart('/'), context.Request.Url.Query.TrimStart('?'), TextWriter.Null)
        {
            _context = context;
            using (var copy = new MemoryStream())
            {
                context.Request.InputStream.CopyTo(copy);
                _body = copy.ToArray();
            }
        }

        public override string GetHttpVerbName()
        {
            return _context.Request.HttpMethod;
        }

        public override string GetKnownRequestHeader(int index)
        {
            return _context.Request.Headers[GetKnownRequestHeaderName(index)];
        }

        public override string GetUnknownRequestHeader(string name)
        {
            return _context.Request.Headers[name];
        }

        public override byte[] GetPreloadedEntityBody()
        {
            return _body;
        }

        public override bool IsEntireEntityBodyIsPreloaded()
        {
            return true;
        }

        public override void SendStatus(int statusCode, string statusDescription)
        {
            _context.Response.StatusCode = statusCode;
        }

        public override void SendKnownResponseHeader(int index, string value)
        {
            SendUnknownResponseHeader(GetKnownResponseHeaderName(index), value);
        }

        public override void SendUnknownResponseHeader(string name, string value)
        {
            // HttpListener decides these on its own.
            if (name == "Content-Length" || name == "Connection" || name == "Server")
            {
                return;
            }

            if (name == "Content-Type")
            {
                _context.Response.ContentType = value;
            }
            else
            {
                _context.Response.Headers.Add(name, value);
            }
        }

        public override void SendResponseFromMemory(byte[] data, int length)
        {
            _context.Response.OutputStream.Write(data, 0, length);
        }

        public override void SendResponseFromFile(string filename, long offset, long length)
        {
            using (var file = File.OpenRead(filename))
            {
                file.Position = offset;
                file.CopyTo(_context.Response.OutputStream);
            }
        }

        public override void EndOfRequest()
        {
            _context.Response.Close();
        }
    }
}
