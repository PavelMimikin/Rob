using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.Party;

namespace Models.Data.Party
{
	public class RegionUserPartyData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CPartyId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsRequesting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<PartyInviteSlotDescription, UserPartyInviteData> _003CInvites_003Ek__BackingField;

		public IPrimitiveData<string> PartyId
		{
			[CompilerGenerated]
			get
			{
				return _003CPartyId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsRequesting
		{
			[CompilerGenerated]
			get
			{
				return _003CIsRequesting_003Ek__BackingField;
			}
		}

		public ReferenceMapData<PartyInviteSlotDescription, UserPartyInviteData> Invites
		{
			[CompilerGenerated]
			get
			{
				return _003CInvites_003Ek__BackingField;
			}
		}
	}
}
