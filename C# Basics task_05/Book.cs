using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Basics_task_05
{
  
    public class Book
    {
        private string password = "secret";
        internal int copiesInStock = 5;
        public string Title;
        public Genre BookGenre { get; set; }
    
}
}
