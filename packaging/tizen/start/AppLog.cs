// The last lines of the app's log (data/applog.log), for the screen that explains a start that failed. Web addresses are
// cut to their host: they can hold an add-on's key, and this text ends up in a photo or a report.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace StremioOrigin.Start
{
    public static class AppLog
    {
        const int ReadBytes = 32 * 1024, LineLength = 100;
        static readonly Regex Address = new Regex(@"(\w+://[^/\s?#]*)\S*");
        static readonly Regex Time = new Regex(@"^\d{4}-\d\d-\d\dT(\d\d:\d\d:\d\d)\S*\s*");

        public static List<string> LastLines(string dataDir)
        {
            var lines = new List<string>();
            try
            {
                using (var f = new FileStream(Path.Combine(dataDir, "applog.log"), FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    f.Seek(-Math.Min(f.Length, ReadBytes), SeekOrigin.End);
                    using (var r = new StreamReader(f, Encoding.UTF8))
                        for (string l = r.ReadLine(); l != null; l = r.ReadLine()) if (l.Trim().Length > 0) lines.Add(l);
                }
            }
            catch { }
            return lines;
        }

        // the crash handler's lines come last in the log of a start that crashed: only the end counts
        public static bool EndsInCrash(IList<string> lines)
        {
            return lines.Count > 0 && lines[lines.Count - 1].StartsWith("[crash]");
        }

        // up to "count" lines worth showing: the crash's first ones, else the log's last ones
        public static List<string> Explain(IList<string> lines, int count)
        {
            var shown = new List<string>();
            if (EndsInCrash(lines))
            {
                int from = lines.Count - 1;
                while (from > 0 && !lines[from].StartsWith("[crash] signal")) from--;
                for (int i = from; i < lines.Count && shown.Count < count; i++) shown.Add(Short(lines[i]));
                return shown;
            }
            for (int i = Math.Max(0, lines.Count - count); i < lines.Count; i++) shown.Add(Short(lines[i]));
            return shown;
        }

        public static string Short(string line)
        {
            line = Address.Replace(Time.Replace(line, "$1 "), "$1");
            return line.Length > LineLength ? line.Substring(0, LineLength) : line;
        }
    }
}
