using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowManagement.Models
{
    public class Pessoa
    {
        public Guid Id { get; set; }
        public string Nome { get; set; }
        public string  Documento { get; set; }
        public string Email { get; set; }

        override public string ToString()
        {
            return $"{Nome} | {Documento} | {Email}";
        }
    }
}
