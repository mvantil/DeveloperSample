using DeveloperSample.ClassRefactoring.Enums;
using DeveloperSample.ClassRefactoring.Interfaces;

namespace DeveloperSample.ClassRefactoring;

public class Swallow
{
    public SwallowType Type { get; }
    public SwallowLoad Load { get; private set; }
    private readonly ISwallowSpeedCalculator _speedCalculator;

    public Swallow(SwallowType swallowType, ISwallowSpeedCalculator speedCalculator)
    {
        Type = swallowType;
        _speedCalculator = speedCalculator;
    }

    public void ApplyLoad(SwallowLoad load)
    {
        Load = load;
    }

    public double GetAirspeedVelocity()
    {
        return _speedCalculator.GetAirspeedVelocity(this);
    }
}
