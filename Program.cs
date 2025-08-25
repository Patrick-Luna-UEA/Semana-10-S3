using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using PdfSharpCore.Pdf;
using PdfSharpCore.Drawing;

namespace CampaniaVacunacion
{
    class Program
    {
        static void Main(string[] args)
        {
            // Universo de 500 ciudadanos
            HashSet<string> universo = new HashSet<string>();
            for (int i = 1; i <= 500; i++)
            {
                universo.Add("Ciudadano " + i);
            }

            Random aleatorio = new Random();

            // Subconjunto Pfizer
            HashSet<string> pfizer = new HashSet<string>();
            while (pfizer.Count < 75)
            {
                int id = aleatorio.Next(1, 501);
                pfizer.Add("Ciudadano " + id);
            }

            // Subconjunto AstraZeneca
            HashSet<string> astrazeneca = new HashSet<string>();
            while (astrazeneca.Count < 75)
            {
                int id = aleatorio.Next(1, 501);
                astrazeneca.Add("Ciudadano " + id);
            }

            // Operaciones de conjuntos
            var noVacunados = universo.Except(pfizer.Union(astrazeneca)).ToList();
            var ambasDosis = pfizer.Intersect(astrazeneca).ToList();
            var soloPfizer = pfizer.Except(astrazeneca).ToList();
            var soloAstrazeneca = astrazeneca.Except(pfizer).ToList();

            // Resultados en consola
            Console.WriteLine("Total ciudadanos: " + universo.Count);
            Console.WriteLine("Pfizer: " + pfizer.Count);
            Console.WriteLine("AstraZeneca: " + astrazeneca.Count);
            Console.WriteLine("Ambas dosis: " + ambasDosis.Count);
            Console.WriteLine("Solo Pfizer: " + soloPfizer.Count);
            Console.WriteLine("Solo AstraZeneca: " + soloAstrazeneca.Count);
            Console.WriteLine("No vacunados: " + noVacunados.Count);

            Console.WriteLine("\n--- Listados de Ciudadanos ---");

            Console.WriteLine("\nNo vacunados:");
            foreach (var c in noVacunados) Console.WriteLine(c);

            Console.WriteLine("\nAmbas dosis:");
            foreach (var c in ambasDosis) Console.WriteLine(c);

            Console.WriteLine("\nSolo Pfizer:");
            foreach (var c in soloPfizer) Console.WriteLine(c);

            Console.WriteLine("\nSolo AstraZeneca:");
            foreach (var c in soloAstrazeneca) Console.WriteLine(c);

            // Generar PDF
            PdfDocument document = new PdfDocument();
            document.Info.Title = "Reporte de Vacunación COVID-19";
            PdfPage page = document.AddPage();
            XGraphics gfx = XGraphics.FromPdfPage(page);
            XFont font = new XFont("Verdana", 10, XFontStyle.Regular);

            double y = 20;
            gfx.DrawString("Reporte de Vacunación COVID-19", new XFont("Verdana", 14, XFontStyle.Bold), XBrushes.Black, new XRect(0, y, page.Width, 20), XStringFormats.TopCenter);
            y += 30;

            void EscribirGrupo(string titulo, List<string> lista)
            {
                gfx.DrawString(titulo, font, XBrushes.Black, 20, y);
                y += 15;
                foreach (var c in lista)
                {
                    if (y > page.Height - 40)
                    {
                        page = document.AddPage();
                        gfx = XGraphics.FromPdfPage(page);
                        y = 20;
                    }
                    gfx.DrawString(c, font, XBrushes.Black, 40, y);
                    y += 12;
                }
                y += 10;
            }

            EscribirGrupo("No vacunados:", noVacunados);
            EscribirGrupo("Ambas dosis:", ambasDosis);
            EscribirGrupo("Solo Pfizer:", soloPfizer);
            EscribirGrupo("Solo AstraZeneca:", soloAstrazeneca);

            // Guardar el PDF
            string pdfPath = "ReporteVacunacion.pdf";
            using (FileStream fs = new FileStream(pdfPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(fs);
            }
            Console.WriteLine($"\nPDF generado: {pdfPath}");
        }
    }
}