using System;
using System.Collections.Generic;

namespace Komfort.App.Data
{
    public static class ManufacturingTimeCalculator
    {
        /// <summary>Время изготовления = сумма часов по цехам, целое неотрицательное (округление вверх).</summary>
        public static int Calculate(IEnumerable<double> hoursInWorkshops)
        {
            double totalHours = 0;
            foreach (double hours in hoursInWorkshops)
            {
                if (hours > 0)
                {
                    totalHours += hours;
                }
            }
            return (int)Math.Ceiling(Math.Round(totalHours, 9));
        }
    }
}
