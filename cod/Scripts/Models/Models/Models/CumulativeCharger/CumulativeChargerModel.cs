using System.Runtime.CompilerServices;
using Models.Data;
using Models.Models.PrimitiveModel;
using Models.References.CumulativeObjects;

namespace Models.Models.CumulativeCharger
{
	public class CumulativeChargerModel
	{
		[CompilerGenerated]
		private readonly LocationCumulativeChargerDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CChargeReadyModel_003Ek__BackingField;

		public LocationCumulativeChargerDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> ChargeReadyModel
		{
			[CompilerGenerated]
			get
			{
				return _003CChargeReadyModel_003Ek__BackingField;
			}
		}

		public CumulativeChargerModel(CumulativeChargerData data, LocationCumulativeChargerDescription description)
		{
		}

		public void Reset()
		{
		}
	}
}
