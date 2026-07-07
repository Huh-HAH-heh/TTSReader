using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookReader.Logging
{
    public class Logger
    {

   
        public void Info(string category, string message)
        {
            Write("INFO ", category, message);
        }

        public void Warn(string category, string message)
        {
            Write("WARN ", category, message);
        }

        public void Error(string category, string message)
        {
            Write("ERROR", category, message);
        }

        private void Write(string level, string category, string message)
        {
            System.Diagnostics.Debug.WriteLine(
                $"[{DateTime.Now:HH:mm:ss}] [{level}] [{category}] {message}");
        }
    }
}
