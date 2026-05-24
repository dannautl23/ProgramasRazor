using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ProgramasRazor.Pages.Cifrado
{
    public class CifradoModel : PageModel
    {
        private static readonly char[] Alfabeto =
            {'A','B','C','D','E','F','G','H','I','J','K','L','M',
             'N','O','P','Q','R','S','T','U','V','X','Y','Z'};

        [BindProperty]
        public string Mensaje { get; set; } = "";

        [BindProperty]
        public int Desplazamiento { get; set; }

        [BindProperty]
        public string Operacion { get; set; } = "cifrar";

        public string Resultado { get; set; } = "";
        public bool Procesado { get; set; } = false;

        public void OnGet() { }

        public void OnPost()
        {
            Resultado = ProcesarMensaje(Mensaje.ToUpper(), Desplazamiento, Operacion == "cifrar");
            Procesado = true;
        }

        private string ProcesarMensaje(string texto, int n, bool cifrar)
        {
            var sb = new System.Text.StringBuilder();
            int dir = cifrar ? 1 : -1;

            foreach (char c in texto)
            {
                int idx = Array.IndexOf(Alfabeto, c);
                if (idx >= 0)
                {
                    // Rotar dentro del alfabeto de 25 letras
                    int nuevoIdx = ((idx + dir * n) % 25 + 25) % 25;
                    sb.Append(Alfabeto[nuevoIdx]);
                }
                else
                {
                    sb.Append(c); // conservar espacios y caracteres especiales
                }
            }
            return sb.ToString();
        }
    }
}