using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowManagement.Models
{
    public class Produto
    {
        public Guid Id { get; set; }
        public string Nome { get; set; }
        public double Preco { get; set; }

        override public string ToString()
        {
            return $"{Nome} - {Preco:C2}";
        }
    }
}
