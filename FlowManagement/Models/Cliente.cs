using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowManagement.Models
{
    public class Cliente : Pessoa
    {
        public string Contato { get; set; }

        override public string ToString()
        {
            return $"{Nome} | {Documento} | {Email} | {Contato}";
        }
    }
}
