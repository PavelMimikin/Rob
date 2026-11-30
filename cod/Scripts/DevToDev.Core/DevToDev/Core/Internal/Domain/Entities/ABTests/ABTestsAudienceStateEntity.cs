using DevToDev.Core.Internal.Backends.Json.Identification;
using DevToDev.Core.Internal.Domain.Entities.Events;
using Newtonsoft.Json.Linq;

namespace DevToDev.Core.Internal.Domain.Entities.ABTests
{
	internal class ABTestsAudienceStateEntity
	{
		public double? DisplayDiagonal { get; set; }

		public string Country { get; set; }

		public string Language { get; set; }

		public long UserLevel { get; set; }

		public PeopleEventEntity PeopleEvent { get; set; }

		public bool Payer { get; set; }

		public long? Lifetime { get; set; }

		public long? Created { get; set; }

		public bool? IsNewUser { get; set; }

		public string FirstVersion { get; set; }

		public long? PayingCapacity { get; set; }

		public long? PaymentsCount { get; set; }

		public double? PaymentsSum { get; set; }

		public long? SBSPaymentsCount { get; set; }

		public double? SBSPaymentsSum { get; set; }

		public long? Channel { get; set; }

		public long? Campaign { get; set; }

		public void SetAudienceLocalData(AudienceLocalData localData)
		{
		}

		public void SetPeopleEventData(PeopleEventEntity peopleData)
		{
		}

		public void SetBackendUserData(UserDataJson backendUserData)
		{
		}

		public void Merge(ABTestsAudienceStateEntity state)
		{
		}

		public void SetUserData(UserDataJson userData)
		{
		}

		public void UpdateLifetime()
		{
		}

		public JObject ToJsonObject()
		{
			return null;
		}
	}
}
