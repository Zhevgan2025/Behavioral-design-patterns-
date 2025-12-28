using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace Container {

    public sealed class CarPropertyChangedEventArgs : EventArgs
    {
        public string PropertyName { get; }
        public object? OldValue { get; }
        public object? NewValue { get; }

        public CarPropertyChangedEventArgs(string propertyName, object? oldValue, object? newValue)
        {
            PropertyName = propertyName;
            OldValue = oldValue;
            NewValue = newValue;
        }
    }

    abstract class Car
    {
        public event EventHandler<CarPropertyChangedEventArgs>? PropertyChangedDetailed;

        private double _weight;
        public double Weight
        {
            get => _weight;
            set => SetField(ref _weight, value, nameof(Weight));
        }

        private double _maxSpeed;
        public double MaxSpeed
        {
            get => _maxSpeed;
            set => SetField(ref _maxSpeed, value, nameof(MaxSpeed));
        }

        private double _lenght;
        public double Lenght
        {
            get => _lenght;
            set => SetField(ref _lenght, value, nameof(Lenght));
        }

        protected Car(double weight, double maxSpeed, double lenght)
        {
            _weight = weight;
            _maxSpeed = maxSpeed;
            _lenght = lenght;
        }

        protected void SetField<T>(ref T field, T value, string propertyName)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return;

            var oldValue = field;
            field = value;

            PropertyChangedDetailed?.Invoke(
                this,
                new CarPropertyChangedEventArgs(propertyName, oldValue, value)
            );
        }

        public override string ToString() =>
            $"Weight = {Weight}, MaxSpeed = {MaxSpeed}, Lenght = {Lenght}";

        public abstract Car Clone();
    }

    class Vehicle : Car
    {
        private string _wheelDrive;
        public string WheelDrive
        {
            get => _wheelDrive;
            set => SetField(ref _wheelDrive, value, nameof(WheelDrive));
        }

        private string _color;
        public string Color
        {
            get => _color;
            set => SetField(ref _color, value, nameof(Color));
        }

        private string _classType;
        public string ClassType
        {
            get => _classType;
            set => SetField(ref _classType, value, nameof(ClassType));
        }

        public Vehicle(double weight, double length, double maxSpeed, string wheelDrive, string color, string classType)
            : base(weight, maxSpeed, length)
        {
            _wheelDrive = wheelDrive;
            _color = color;
            _classType = classType;
        }

        public override Car Clone() => (Car)this.MemberwiseClone();

        public override string ToString() =>
            base.ToString() + $", WheelDrive={WheelDrive}, Color={Color}, ClassType={ClassType}";
    }

    class Cargo : Car
    {
        private double _tonnage;
        public double Tonnage
        {
            get => _tonnage;
            set => SetField(ref _tonnage, value, nameof(Tonnage));
        }

        private double _tankVolume;
        public double TankVolume
        {
            get => _tankVolume;
            set => SetField(ref _tankVolume, value, nameof(TankVolume));
        }

        private int _axlesCount;
        public int AxlesCount
        {
            get => _axlesCount;
            set => SetField(ref _axlesCount, value, nameof(AxlesCount));
        }

        public Cargo(double weight, double length, double maxSpeed, double tonnage, double tankVolume, int axlesCount)
            : base(weight, maxSpeed, length)
        {
            _tonnage = tonnage;
            _tankVolume = tankVolume;
            _axlesCount = axlesCount;
        }

        public override Car Clone() => (Car)this.MemberwiseClone();

        public override string ToString() =>
            base.ToString() + $", Tonnage={Tonnage}, TankVolume={TankVolume}, AxlesCount={AxlesCount}";
    }

    class Tank : Car
    {
        private int _projectilecaliber;
        public int Projectilecaliber
        {
            get => _projectilecaliber;
            set => SetField(ref _projectilecaliber, value, nameof(Projectilecaliber));
        }

        private int _shotsPerMinute;
        public int ShotsPerMinute
        {
            get => _shotsPerMinute;
            set => SetField(ref _shotsPerMinute, value, nameof(ShotsPerMinute));
        }

        private int _crewSize;
        public int CrewSize
        {
            get => _crewSize;
            set => SetField(ref _crewSize, value, nameof(CrewSize));
        }

        public Tank(double weight, double length, double maxSpeed, int projectilecaliber, int shotsPerMinute, int crewSize)
            : base(weight, maxSpeed, length)
        {
            _projectilecaliber = projectilecaliber;
            _shotsPerMinute = shotsPerMinute;
            _crewSize = crewSize;
        }

        public override Car Clone() => (Car)this.MemberwiseClone();

        public override string ToString() =>
            base.ToString() + $", Projectilecaliber={Projectilecaliber}, ShotsPerMinute={ShotsPerMinute}, CrewSize={CrewSize}";
    }


}
