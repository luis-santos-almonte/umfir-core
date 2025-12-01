using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UMFIR.Shared
{
    public static class utilitario
    {
        public static DateTime MoverAlProximoDiaHabil(DateTime fecha)
        {
            // Verifica si la fecha es sábado o domingo
            if (fecha.DayOfWeek == DayOfWeek.Saturday || fecha.DayOfWeek == DayOfWeek.Sunday)
            {
                // Mueve la fecha al próximo día hábil (lunes)
                fecha = fecha.AddDays(1);
            }

            return fecha;
        }
        public static DateTime SumarDiasAFecha(DateTime fechaOriginal, int diasASumar)
        {
            // Utiliza el método AddDays de la clase DateTime para sumar días a la fecha original
            DateTime nuevaFecha = fechaOriginal.AddDays(diasASumar);

            // Si la fecha cae en sábado o domingo, ajustarla al siguiente lunes
            while (nuevaFecha.DayOfWeek == DayOfWeek.Saturday || nuevaFecha.DayOfWeek == DayOfWeek.Sunday)
            {
                nuevaFecha = nuevaFecha.AddDays(1);
            }

            return nuevaFecha;
        }
    }
}
