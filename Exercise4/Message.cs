using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSHARP_UPR4
{
    internal class Message
    {
        public string Author { get; set; }
        public string Text { get; set; }
        public DateTime Date { get; set; }
        public bool IsEdited { get; set; }

        public void Deconstruct(out string Author, out string Text, out DateTime Date, out bool IsEdited)
        {
            Author = this.Author;
            Text = this.Text;
            Date = this.Date;
            IsEdited = this.IsEdited;
        }
    }
}
