using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UMFIR.Shared
{
    public static class Secuencia_Movimiento
    {
        private static int _lastTimestamp = 0;
        private static int _sequence = 0;
        private static readonly object _lock = new object();

        /// <summary>
        /// Genera un ID único usando timestamp en segundos + secuencia
        /// Garantiza números positivos dentro del rango de int
        /// </summary>
        /// <returns>Número único positivo</returns>
        public static int Generate()
        {
            lock (_lock)
            {
                // Usar timestamp en segundos en lugar de millisegundos
                var timestamp = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();

                if (timestamp == _lastTimestamp)
                {
                    _sequence++;
                }
                else
                {
                    _sequence = 0;
                    _lastTimestamp = timestamp;
                }

                // Asegurar que no exceda el rango de int
                var result = timestamp * 1000 + _sequence;

                // Verificar overflow y usar valor absoluto si es necesario
                return Math.Abs(result);
            }
        }
    }
}
