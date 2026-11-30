using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.Models.LocationBounds;

namespace Models.Data.Party
{
	public class BattlePartyData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CBecomeRobberReadyCheckEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CBecomeRobberEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PartyVehiclesData _003CVehicles_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CCopRecruitingReadyCheckEndTs_003Ek__BackingField;

		public IPrimitiveData<long> BecomeRobberReadyCheckEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CBecomeRobberReadyCheckEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> BecomeRobberEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CBecomeRobberEntityId_003Ek__BackingField;
			}
		}

		public PartyVehiclesData Vehicles
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicles_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> CopRecruitingReadyCheckEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CCopRecruitingReadyCheckEndTs_003Ek__BackingField;
			}
		}

		public BattlePartyData(LocationBoundsModel locationBoundsModel)
		{
		}
	}
}
