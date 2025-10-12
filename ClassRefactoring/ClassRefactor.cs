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

    public class SwallowFactory
    {
        public ISwallow GetSwallow(SwallowType swallowType)
        {
            ISwallow iSwallow = null;
            if (swallowType == SwallowType.African)
            {
                iSwallow = new AfricanSwallow(swallowType);
            }
            if (swallowType == SwallowType.European)
            {
                iSwallow = new EuropeanSwallow(swallowType);
            }
            return iSwallow;
        }
    }

    public class AfricanSwallow : ISwallow
    {
        public SwallowType Type { get; }
        public SwallowLoad Load { get; private set; }

        public AfricanSwallow(SwallowType swallowType)
        {
            Type = swallowType;
        }
        public void ApplyLoad(SwallowLoad load)
        {
            Load = load;
        }

        public double GetAirspeedVelocity()
        {
            if (Type == SwallowType.African && Load == SwallowLoad.None)
            {
                return 22;
            }
            if (Type == SwallowType.African && Load == SwallowLoad.Coconut)
            {
                return 18;
            }
            throw new InvalidOperationException();
        }
    }

    public class EuropeanSwallow : ISwallow
    {
        public SwallowType Type { get; }
        public SwallowLoad Load { get; private set; }
        public EuropeanSwallow(SwallowType swallowType)
        {
            Type = swallowType;
        }
        public void ApplyLoad(SwallowLoad load)
        {
            Load = load;
        }

        public double GetAirspeedVelocity()
        {
            if (Type == SwallowType.European && Load == SwallowLoad.None)
            {
                return 20;
            }
            if (Type == SwallowType.European && Load == SwallowLoad.Coconut)
            {
                return 16;
            }
            throw new InvalidOperationException();
        }
    }
}