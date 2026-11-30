using System.Collections.Generic;

namespace DevToDev.Core.Internal.Domain.Entities.ABTests
{
	internal class ABTestsExperimentMaskEntity
	{
		public long ExperimentId { get; set; }

		public List<string> EventKeysMask { get; set; }
	}
}
