using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfacessss
{
    internal interface IContrato
    {
        void CrearAlumno();
        void EliminarAlumno();

        void ModificarAlumno();


        void consultarAlumno();

        int ContarAlumnos();

        void ExportarExcel();
    }
}
