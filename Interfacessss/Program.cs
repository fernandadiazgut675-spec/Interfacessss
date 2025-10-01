using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfacessss
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Contrato contrato = new Contrato();

            while (true)
            {
                switch (Menu())
                {
                    case 1:
                        contrato.CrearAlumno();
                        break;
                    case 2:
                        contrato.EliminarAlumno();
                        break;
                    case 3:
                        contrato.ModificarAlumno();
                        break;
                    case 4:
                        contrato.consultarAlumno();
                        break;
                    case 5:
                        contrato.ContarAlumnos();
                        break;
                    case 6:
                        contrato.ExportarExcel();
                        break;

                    default:
                        break;
                }
            }
           
        }
        static int Menu()
        {
            Console.WriteLine("1-Crear Alumno");
            Console.WriteLine("2-Eliminar Alumno");
            Console.WriteLine("3-Modificar Alumno");
            Console.WriteLine("4-Consultar Alumno");
            Console.WriteLine("5-Contar Alumnos");
            Console.WriteLine("6-Exportar a Excel");
            Console.WriteLine("7-Salir");
            int opc = int.Parse(Console.ReadLine());
            return opc;
        }
    }
}
