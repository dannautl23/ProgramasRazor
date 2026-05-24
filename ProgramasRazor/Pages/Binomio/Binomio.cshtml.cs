using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ProgramasRazor.Pages.Binomio
{
    public class BinomioModel : PageModel
    {
        [BindProperty] public double A { get; set; }
        [BindProperty] public double B { get; set; }
        [BindProperty] public double X { get; set; }
        [BindProperty] public double Y { get; set; }
        [BindProperty] public int N { get; set; }

        public double Resultado { get; set; }
        public List<string> Terminos { get; set; } = new();
        public bool Calculado { get; set; } = false;

        public void OnGet() { }

        public void OnPost()
        {
            Resultado = 0;
            Terminos.Clear();

            for (int k = 0; k <= N; k++)
            {
                long coef = Combinatoria(N, k);
                double ax = Math.Pow(A * X, N - k);
                double by = Math.Pow(B * Y, k);
                double termino = coef * ax * by;
                Resultado += termino;

                Terminos.Add($"C({N},{k}) * (ax)^{N - k} * (by)^{k} = {coef} * {ax:F2} * {by:F2} = {termino:F4}");
            }
            Calculado = true;
        }

        private long Combinatoria(int n, int k)
        {
            if (k == 0 || k == n) return 1;
            long num = Factorial(n);
            long den = Factorial(k) * Factorial(n - k);
            return num / den;
        }

        private long Factorial(int n)
        {
            if (n <= 1) return 1;
            long r = 1;
            for (int i = 2; i <= n; i++) r *= i;
            return r;
        }
    }
}