using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebTest12.Pages
{
    public class CalculadoraModel : PageModel
    {
        [BindProperty]
        public int Numero1 { get; set; }

        [BindProperty]
        public int Numero2 { get; set; }

        [BindProperty]
        public string Operacion { get; set; } = string.Empty;

        public int Resultado { get; set; }
        public bool MostrarResultado { get; set; } = false;

        public void OnPost()
        {
            MostrarResultado = true;

            switch (Operacion)
            {
                case "sumar":
                    Resultado = Numero1 + Numero2;
                    break;

                case "restar":
                    Resultado = Numero1 - Numero2;
                    break;

                case "multiplicar":
                    Resultado = Numero1 * Numero2;
                    break;
            }
        }
    }

}
