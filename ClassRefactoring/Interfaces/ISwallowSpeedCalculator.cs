namespace DeveloperSample.ClassRefactoring.Interfaces;

/// <summary>
/// Responsible to calculate the Airspeed
/// </summary>
public interface ISwallowSpeedCalculator
{
    /// <summary>
    /// Calculates the Air speed for a given object.
    /// </summary>
    /// <param name="swallow"></param>
    /// <returns>Returns Air speed</returns>
    double GetAirspeedVelocity(Swallow swallow);
}
