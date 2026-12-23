using System.Configuration;

namespace School.Legacy.Data
{
    public static class Gradebooks
    {
        public static IGradebook Open()
        {
            var setting = ConfigurationManager.ConnectionStrings["School"];
            return setting == null || string.IsNullOrEmpty(setting.ConnectionString)
                ? (IGradebook)new SampleGradebook()
                : new SqlGradebook(setting.ConnectionString);
        }
    }
}
