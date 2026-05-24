using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ProgramasRazor.Pages.Estadistica
{
    public class EstadisticaModel : PageModel
    {
        public int[] Arreglo { get; set; } = Array.Empty<int>();
        public int[] Ordenado { get; set; } = Array.Empty<int>();
        public int Suma { get; set; }
        public double Promedio { get; set; }
        public List<int> Moda { get; set; } = new();
        public double Mediana { get; set; }
        public bool Calculado { get; set; } = false;

        public void OnGet() { }

        public void OnPost()
        {
            var rnd = new Random();
            Arreglo = Enumerable.Range(0, 20).Select(_ => rnd.Next(0, 101)).ToArray();
            Ordenado = (int[])Arreglo.Clone();
            Array.Sort(Ordenado);

            Suma = Arreglo.Sum();
            Promedio = Suma / 20.0;

            // Mediana: promedio de los dos valores centrales (índices 9 y 10)
            Mediana = (Ordenado[9] + Ordenado[10]) / 2.0;

            // Moda: valor(es) con mayor frecuencia
            var frecuencias = Ordenado.GroupBy(n => n)
                                      .ToDictionary(g => g.Key, g => g.Count());
            int maxFrec = frecuencias.Values.Max();
            Moda = frecuencias.Where(p => p.Value == maxFrec)
                              .Select(p => p.Key).ToList();

            Calculado = true;
        }
    }
}