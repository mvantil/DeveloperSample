using System;

namespace DeveloperSample.ClassRefactoring
{
    public enum SwallowType
    {
        African, European
    }

    public enum SwallowLoad
    {
        None, Coconut
    }

    public interface IAirspeedCalculator
    {
        double GetSpeed(SwallowLoad load);
    }

    public class AfricanSwallowAirspeedCalculator : IAirspeedCalculator
    {
        public double GetSpeed(SwallowLoad load)
        {
            return load switch
            {
                SwallowLoad.None => 22,
                SwallowLoad.Coconut => 18,
                _ => throw new InvalidOperationException()
            };
        }
    }

    public class EuropeanSwallowAirspeedCalculator : IAirspeedCalculator
    {
        public double GetSpeed(SwallowLoad load)
        {
            return load switch
            {
                SwallowLoad.None => 20,
                SwallowLoad.Coconut => 16,
                _ => throw new InvalidOperationException()
            };
        }
    }

    public class SwallowFactory
    {
        public Swallow GetSwallow(SwallowType swallowType)
        {
            return swallowType switch
            {
                SwallowType.African =>
                    new Swallow(swallowType, new AfricanSwallowAirspeedCalculator()),

                SwallowType.European =>
                    new Swallow(swallowType, new EuropeanSwallowAirspeedCalculator()),

                _ => throw new InvalidOperationException()
            };
        }
    }

    public class Swallow
    {
        private readonly IAirspeedCalculator _airspeedCalculator;

        public SwallowType Type { get; }
        public SwallowLoad Load { get; private set; } = SwallowLoad.None;

        public Swallow(SwallowType type, IAirspeedCalculator airspeedCalculator)
        {
            Type = type;
            _airspeedCalculator = airspeedCalculator;
        }

        public void ApplyLoad(SwallowLoad load)
        {
            Load = load;
        }

        public double GetAirspeedVelocity()
        {
            return _airspeedCalculator.GetSpeed(Load);
        }
    }
}