using System;

namespace StrategyDemo
{
    public interface IDiscountStrategy
    {
        decimal Apply(decimal price);
    }

    public class NoDiscount : IDiscountStrategy
    {
        public decimal Apply(decimal price) => price;
    }

    public class StudentDiscount : IDiscountStrategy
    {
        public decimal Apply(decimal price) => price * 0.9m; // -10%
    }

    public class VipDiscount : IDiscountStrategy
    {
        public decimal Apply(decimal price) => price * 0.8m; // -20%
    }

    public class Checkout
    {
        private IDiscountStrategy _strategy;

        public Checkout(IDiscountStrategy strategy)
        {
            _strategy = strategy;
        }

        public void SetStrategy(IDiscountStrategy strategy) => _strategy = strategy;

        public decimal GetFinalPrice(decimal price) => _strategy.Apply(price);
    }

    internal class Program
    {
        static void Main()
        {
            var checkout = new Checkout(new NoDiscount());
            Console.WriteLine(checkout.GetFinalPrice(100));

            checkout.SetStrategy(new StudentDiscount());
            Console.WriteLine(checkout.GetFinalPrice(100));

            checkout.SetStrategy(new VipDiscount());
            Console.WriteLine(checkout.GetFinalPrice(100));
        }
    }
}

