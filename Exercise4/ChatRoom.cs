using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSHARP_UPR4
{
    internal class ChatRoom
    {
        public string Name { get; set; }
        public List<Contact> Contacts { get; set; } = new List<Contact>();
        public List<Message> Messages { get; set; } = new List<Message>();

        public (string, int, string) GetMessageStatistics()
        {

            var topUser = (
               from m in Messages
               group m by m.Author into g
               orderby g.Count() descending
               select new
               {
                   Author = g.Key,
                   MessageCount = g.Count()
               }
            ).FirstOrDefault();

            string minText = Messages.Where(x => x.Author == topUser.Author).Min(x => x.Text).ToString();

            return (topUser.Author, topUser.MessageCount, minText);
        }
    }
}
