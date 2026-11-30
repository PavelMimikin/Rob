using DevToDev.Core.Internal.Domain.Entities.ABTests;
using DevToDev.Core.Internal.Storages;

namespace DevToDev.Core.Internal.Domain.Models.ABTests
{
	internal class ABTestsExperimentStateEntity : DbModel
	{
		public long UserId
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public long ExperimentId
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public bool RunAbility
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public ABTestsExperimentMarkerEntity Involvement
		{
			get
			{
				return null;
			}
			set
			{
			}
		}
	}
}
