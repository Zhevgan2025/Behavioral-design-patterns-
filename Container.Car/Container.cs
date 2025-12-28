using System;
using System.Collections.Generic;

namespace Container
{
    class Container
    {
        private readonly List<Car> _cars = new();

        public void Add(Car car)
        {
            _cars.Add(car);

            Console.WriteLine($"[Container] Added: {car.GetType().Name}");

            car.PropertyChangedDetailed += OnCarPropertyChanged;
        }

        private void OnCarPropertyChanged(object? sender, CarPropertyChangedEventArgs e)
        {
            var carType = sender?.GetType().Name ?? "UnknownCar";

            Console.WriteLine(
                $"[Container] {carType}: {e.PropertyName} changed: {e.OldValue} -> {e.NewValue}"
            );
        }
    }
}
