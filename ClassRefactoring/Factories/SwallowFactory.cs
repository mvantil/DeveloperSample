using DeveloperSample.ClassRefactoring.Enums;
using DeveloperSample.ClassRefactoring.Interfaces;
using System;
using System.Collections.Generic;

namespace DeveloperSample.ClassRefactoring.Factories;

public class SwallowFactory
{
    private readonly Dictionary<SwallowType, ISwallowSpeedCalculator> _speedCalculators;

    public SwallowFactory()
    {
        _speedCalculators = new Dictionary<SwallowType, ISwallowSpeedCalculator>()
        {
            {SwallowType.African, new AfricanSwallowSpeedCalculator()},
            {SwallowType.European, new EuropeanSwallowSpeedCalculator()}
        };
    }

    public Swallow GetSwallow(SwallowType swallowType)
    {
        if (!_speedCalculators.ContainsKey(swallowType))
        {
            throw new ArgumentException($"Swallow type {swallowType} not supported.", nameof(swallowType));
        }

        return new Swallow(swallowType, _speedCalculators[swallowType]);
    }
}
