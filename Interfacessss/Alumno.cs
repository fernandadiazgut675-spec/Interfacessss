using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfacessss
{
    internal class Alumno : Persona
    {
        public int Matricula { get; set; }

     
        public Alumno(string nombre, string apellido, int edad, int matricula) : base(nombre, apellido, edad)
        {
            Matricula = matricula;
        }

       
        public Alumno() : base(string.Empty, string.Empty, 0) // Provide default values for base class constructor
        {
        }
    }
}
