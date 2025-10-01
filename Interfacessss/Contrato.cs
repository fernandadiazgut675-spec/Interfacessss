using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClosedXML.Excel;

namespace Interfacessss
{
    internal class Contrato : IContrato
    {
        List<Alumno> listalumno = new List<Alumno>();
        Alumno alumno = new Alumno();
        
        public void consultarAlumno()
        {
            if (listalumno.Count == 0)
            {
                Console.WriteLine("No hay alumnos registrados.");
                return;
            }
        }

        public int ContarAlumnos()
        {
            return listalumno.Count;    
        }

        public void CrearAlumno()
        {
            Console.Write("Nombre;");
            string nombre = Console.ReadLine();
            Console.Write("Apellido;");
            string apellido = Console.ReadLine();
            Console.Write("Edad;");
            int edad = int.Parse(Console.ReadLine());
            Console.Write("Matricula;");
            int matricula = int.Parse(Console.ReadLine());
            alumno = new Alumno(nombre, apellido, edad, matricula);
            listalumno.Add(alumno);
        }

        public void EliminarAlumno()
        {
            Console.WriteLine("ingresar la matricula del alumno a eliminar ");
            int matricula = int.Parse(Console.ReadLine());
            var alumnoAEliminar = listalumno.FirstOrDefault(a => a.Matricula == matricula);
            if (alumnoAEliminar != null)
            {
                listalumno.Remove(alumnoAEliminar);
                Console.WriteLine("Alumno eliminado.");
            }
            else
            {
                Console.WriteLine("Alumno no encontrado.");
            }
        }

        public void ModificarAlumno()
        {

            Console.WriteLine("ingresar la matricula del alumno a modificar ");
            int matricula = int.Parse(Console.ReadLine());
            var alumnoAModificar = listalumno.FirstOrDefault(a => a.Matricula == matricula);
            if (alumnoAModificar != null)
            {
                Console.Write("Nuevo Nombre:");
                alumnoAModificar.Nombre = Console.ReadLine();
                Console.Write("Nuevo Apellido:");
                alumnoAModificar.Apellido = Console.ReadLine();
                Console.Write("Nueva Edad:");
                alumnoAModificar.Edad = int.Parse(Console.ReadLine());
                Console.WriteLine("Alumno modificado.");
            }
            else
            {
                Console.WriteLine("Alumno no encontrado.");
            }
        }

        
        public void ExportarExcel()
        {
            if (listalumno == null || listalumno.Count == 0)
            {
                Console.WriteLine("No hay alumnos para exportar");
                return;
            }

            // Ruta fija al escritorio del usuario
            string ruta = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + @"\autos.xlsx";

            // Sintaxis clásica de using
            using (var wb = new XLWorkbook())
            {
                var ws = wb.AddWorksheet("Alumnos ");

                // Encabezados
                ws.Cell(1, 1).Value = "Nombre";
                ws.Cell(1, 2).Value = "Apellido";
                ws.Cell(1, 3).Value = "Edad";
                ws.Cell(1, 4).Value = "Matricula";

                // Datos
                for (int i = 0; i < listalumno.Count; i++)
                {
                    var a = listalumno[i];
                    ws.Cell(i + 2, 1).Value = a.Nombre;
                    ws.Cell(i + 2, 2).Value = a.Apellido;
                    ws.Cell(i + 2, 3).Value = a.Edad;
                    ws.Cell(i + 2, 4).Value = a.Matricula;
                }

                // Estilos
                ws.Row(1).Style.Font.Bold = true;
                ws.Row(1).Style.Fill.BackgroundColor = XLColor.LightGray;
                ws.Column(4).Style.NumberFormat.Format = "#,##0.00";   // Litros
                ws.Column(5).Style.NumberFormat.Format = "$ #,##0.00"; // Costo
                ws.Column(6).Style.NumberFormat.Format = "0";          // Año
                ws.Columns().AdjustToContents();
                ws.RangeUsed().SetAutoFilter();

                // Guardar en escritorio
                wb.SaveAs(ruta);
            }

            Console.WriteLine($"Archivo exportado correctamente en: {ruta}");
        }

    }
}

