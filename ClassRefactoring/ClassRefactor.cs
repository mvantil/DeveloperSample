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

    public interface IVelocityStrategy
    {
        double GetVelocity(SwallowLoad load);
    }

    public class AfricanVelocityStrategy : IVelocityStrategy
    {
        private static readonly Dictionary<SwallowLoad, double> VelocityMap = new()
        {
            { SwallowLoad.None, 22 },
            { SwallowLoad.Coconut, 18 }
        };

        public double GetVelocity(SwallowLoad load)
        {
            if (VelocityMap.TryGetValue(load, out var velocity))
                return velocity;

            throw new InvalidOperationException("Unknown load combination");
        }
    }

    public class EuropeanVelocityStrategy : IVelocityStrategy
    {
        private static readonly Dictionary<SwallowLoad, double> VelocityMap = new()
        {
            { SwallowLoad.None, 20 },
            { SwallowLoad.Coconut, 16 }
        };

        public double GetVelocity(SwallowLoad load)
        {
            if (VelocityMap.TryGetValue(load, out var velocity))
                return velocity;

            throw new InvalidOperationException("Unknown load combination");
        }
    }

    public interface ISwallow
    {
        SwallowType Type { get; }
        SwallowLoad Load { get; }
        void ApplyLoad(SwallowLoad load);
        double GetAirspeedVelocity();
    }

    public class Swallow : ISwallow
    {
        private readonly IVelocityStrategy _strategy;

        public SwallowType Type { get; }
        public SwallowLoad Load { get; private set; }

        public Swallow(SwallowType type, SwallowLoad load = SwallowLoad.None)
        {
            Type = type;
            Load = load;
            _strategy = type switch
            {
                SwallowType.African => new AfricanVelocityStrategy(),
                SwallowType.European => new EuropeanVelocityStrategy(),
                _ => throw new InvalidOperationException("Unknown swallow type")
            };
        }

        public void ApplyLoad(SwallowLoad load)
        {
            Load = load;
        }

        public double GetAirspeedVelocity() => _strategy.GetVelocity(Load);
    }

    public class SwallowFactory
    {
        public ISwallow GetSwallow(SwallowType type, SwallowLoad load = SwallowLoad.None)
        {
            return new Swallow(type, load);
        }
    }
}