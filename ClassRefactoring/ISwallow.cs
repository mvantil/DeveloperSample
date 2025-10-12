using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeveloperSample.ClassRefactoring
{
    public interface ISwallow
    {
        SwallowType Type { get; }
        SwallowLoad Load { get; }
        void ApplyLoad(SwallowLoad load);
        double GetAirspeedVelocity();
    }
}
