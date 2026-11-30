using DevToDev.Core.Internal.Domain.Entities.ABTests;
using DevToDev.Core.Internal.Storages;

namespace DevToDev.Core.Internal.Domain.Models.ABTests
{
	internal class ABTestsProjectEntity : DbModel
	{
		public long ProjectId
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public long ExperimentsVersion
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public ABTestsUserPropertiesEntity UserProperties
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
