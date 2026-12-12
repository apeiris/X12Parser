namespace X12Parser.Specifications.Interfaces
{
    using System.Collections.Generic;

    using X12Parser.Specifications;

    /// <summary>
    /// Provides an interface for container objects
    /// </summary>
    public interface IContainerSpecification
    {
        /// <summary>
        /// Gets the loop ID of the container
        /// </summary>
        string LoopId { get; }

        /// <summary>
        /// Gets the collection of segment specifications
        /// </summary>
        List<SegmentSpecification> SegmentSpecifications { get; }

        /// <summary>
        /// Gets the collection of loop specifications
        /// </summary>
        List<LoopSpecification> LoopSpecifications { get; }        
    }
}
