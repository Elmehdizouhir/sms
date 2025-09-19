using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Dtos
{
    public class LoginDto
    {
        public string Cle { get; set; }
        public string MotDePasse { get; set; }
    }
}