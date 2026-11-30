using System.Collections.Generic;
using DevToDev.Core.Internal.Domain.Entities.ABTests;
using DevToDev.Core.Internal.Storages;

namespace DevToDev.Core.Internal.Domain.Models.ABTests
{
	internal class ABTestsExperimentEntity : DbModel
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

		public long CreationDate
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public long UpdateDate
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public long CompletionDate
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public bool IsTesting
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public IReadOnlyList<ABTestsExperimentParameterEntity> Parameters
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public IReadOnlyList<ABTestsExperimentConditionEntity> Conditions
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
