using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ProgramasRazor.Pages.IMC
{
    public class IMCModel : PageModel
    {
        [BindProperty]
        public double Peso { get; set; }

        [BindProperty]
        public double Altura { get; set; }

        public double ResultadoIMC { get; set; }
        public string Clasificacion { get; set; } = "";
        public string ImagenRecomendacion { get; set; } = "";
        public bool Calculado { get; set; } = false;

        public void OnGet() { }

        public void OnPost()
        {
            if (Altura > 0)
            {
                ResultadoIMC = Peso / (Altura * Altura);
                Calculado = true;

                if (ResultadoIMC < 18)
                {
                    Clasificacion = "Peso Bajo";
                    ImagenRecomendacion = "/img/pesoBajo.png";
                }
                else if (ResultadoIMC < 25)
                {
                    Clasificacion = "Peso Normal";
                    ImagenRecomendacion = "/img/pesoNormal.png";
                }
                else if (ResultadoIMC < 27)
                {
                    Clasificacion = "Sobre Peso";
                    ImagenRecomendacion = "/img/sobrepeso.png";
                }
                else if (ResultadoIMC < 30)
                {
                    Clasificacion = "Obesidad Grado I";
                    ImagenRecomendacion = "/img/obesidad1.png";
                }
                else if (ResultadoIMC < 40)
                {
                    Clasificacion = "Obesidad Grado II";
                    ImagenRecomendacion = "/img/obesidad2.png";
                }
                else
                {
                    Clasificacion = "Obesidad Grado III";
                    ImagenRecomendacion = "/images/obesidad3.png";
                }
            }
        }
    }
}