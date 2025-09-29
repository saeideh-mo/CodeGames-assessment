namespace MiniSimulator.Domain.LogicServiceContract
{
    /// <summary>
    /// Represents a generator for producing random numbers.
    /// </summary>
    public interface IRandomNumberGenerator
    {
        /// <summary>
        /// Returns a random double-precision floating-point number that is greater than or equal to 0.0 and less than
        /// 1.0.
        /// </summary>
        /// <returns>A double-precision floating-point number in the range [0.0, 1.0).</returns>
        double NextDouble();
    }
}
