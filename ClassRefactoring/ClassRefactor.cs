using System;
using System.Collections.Generic;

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
        double GetAirspeed(SwallowLoad load);
    }
    public class SwallowFactory
    {
        public Swallow GetSwallow(SwallowType type) =>
            type switch
            {
                SwallowType.African => new Swallow(new AfricanSwallowAirspeed()),
                SwallowType.European => new Swallow(new EuropeanSwallowAirspeed()),
                _ => throw new ArgumentOutOfRangeException(nameof(type))
            };
    }

    public class Swallow
    {
        private readonly IAirspeedCalculator _airspeedCalculator;

        public SwallowLoad Load { get; private set; }
        public Swallow(IAirspeedCalculator airspeedCalculator)
        {
            _airspeedCalculator = airspeedCalculator;
        }

        public void ApplyLoad(SwallowLoad load)
        {
            Load = load;
        }

        public double GetAirspeedVelocity() =>
            _airspeedCalculator.GetAirspeed(Load);
    }
    public class EuropeanSwallowAirspeed : IAirspeedCalculator
    {
        public double GetAirspeed(SwallowLoad load) =>
            load switch
            {
                SwallowLoad.None => 20,
                SwallowLoad.Coconut => 16,
                _ => throw new InvalidOperationException()
            };
    }
    public class AfricanSwallowAirspeed : IAirspeedCalculator
    {
        public double GetAirspeed(SwallowLoad load) =>
            load switch
            {
                SwallowLoad.None => 22,
                SwallowLoad.Coconut => 18,
                _ => throw new InvalidOperationException()
            };
    }
}