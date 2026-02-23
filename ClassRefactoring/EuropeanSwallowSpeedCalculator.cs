using DeveloperSample.ClassRefactoring.Enums;
using DeveloperSample.ClassRefactoring.Interfaces;
using System;

namespace DeveloperSample.ClassRefactoring;

public class EuropeanSwallowSpeedCalculator: ISwallowSpeedCalculator
{
    /// <inheritdoc/>
    public double GetAirspeedVelocity(Swallow swallow)
    {
        if (swallow.Load == SwallowLoad.None)
            return 20;
        if (swallow.Load == SwallowLoad.Coconut)
            return 16;
        throw new InvalidOperationException("Invalid load for European swallow.");
    }
}
