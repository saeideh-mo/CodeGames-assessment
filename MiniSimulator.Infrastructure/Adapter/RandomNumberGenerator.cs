using MiniSimulator.Domain.LogicServiceContract;

namespace MiniSimulator.Infrastructure.Adapter
{
    /// <summary>
    /// Provides functionality to generate random numbers.
    /// </summary>
    public sealed class RandomNumberGenerator: IRandomNumberGenerator
    {
        private readonly Random _random = new();

        /// <summary>
        /// Returns a random double-precision floating-point number that is greater than or equal to 0.0 and less than
        /// 1.0.
        /// </summary>
        /// <remarks>The value returned is uniformly distributed, meaning all values within the range are
        /// equally likely to be generated.</remarks>
        /// <returns>A double-precision floating-point number in the range [0.0, 1.0).</returns>
        public double NextDouble() => _random.NextDouble();
    }
}
