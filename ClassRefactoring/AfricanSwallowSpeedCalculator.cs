using DeveloperSample.ClassRefactoring.Enums;
using DeveloperSample.ClassRefactoring.Interfaces;
using System;

namespace DeveloperSample.ClassRefactoring
{
    public class AfricanSwallowSpeedCalculator: ISwallowSpeedCalculator
    {
        /// <inheritdoc/>
        public double GetAirspeedVelocity(Swallow swallow)
        {
            if (swallow.Load == SwallowLoad.None)
                return 22;
            if (swallow.Load == SwallowLoad.Coconut)
                return 18;
            throw new InvalidOperationException("Invalid load for African swallow.");
        }
    }
}
