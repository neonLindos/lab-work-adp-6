using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_work_adp_6.task1
{
    public class DeliveryContext
    {
        private IShippingStrategy _shippingStrategy;

        // Метод для установки стратегии доставки
        public void SetShippingStrategy(IShippingStrategy strategy)
        {
            _shippingStrategy = strategy;
        }

        // Метод для расчета стоимости доставки
        public decimal CalculateCost(decimal weight, decimal distance)
        {
            if (_shippingStrategy == null)
            {
                throw new InvalidOperationException("Стратегия доставки не установлена.");
            }
            return _shippingStrategy.CalculateShippingCost(weight, distance);
        }
    }
}
