using System;
using System.Threading;

namespace VeriFactu.Common
{

    /// <summary>
    /// La hora de la AEAT (España peninsular), sea cual sea la zona del servidor. Un servidor en UTC
    /// sigue en el día anterior de 00:00 a 01:00 (02:00 en verano) de Madrid, y con <c>DateTime.Now</c>
    /// rechazaba como futura una factura expedida hoy.
    /// </summary>
    public static class AeatClock
    {

        private static readonly TimeZoneInfo s_Zone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Madrid");

        private static readonly AsyncLocal<DateTime?> s_FixedUtcNow = new AsyncLocal<DateTime?>();

        /// <summary>Fecha y hora de Madrid.</summary>
        public static DateTime Now => TimeZoneInfo.ConvertTimeFromUtc(s_FixedUtcNow.Value ?? DateTime.UtcNow, s_Zone);

        /// <summary>Día de Madrid.</summary>
        public static DateTime Today => Now.Date;

        /// <summary>Fija el instante UTC para el flujo actual (pruebas). Se deshace al liberar.</summary>
        public static IDisposable FixUtcNow(DateTime utcNow)
        {
            var previous = s_FixedUtcNow.Value;
            s_FixedUtcNow.Value = DateTime.SpecifyKind(utcNow, DateTimeKind.Utc);
            return new Restore(previous);
        }

        private sealed class Restore : IDisposable
        {

            private readonly DateTime? m_Previous;

            public Restore(DateTime? previous) => m_Previous = previous;

            public void Dispose() => s_FixedUtcNow.Value = m_Previous;

        }

    }

}
