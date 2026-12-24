using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RenameToFileName
{
    public interface INotifier
    {
        string Send(string message);
    }

    public class ConsoleNotifier : INotifier
    {
        public string Send(string message)
        {
            return message;
        }
    }
}
