using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Map
{
	public class StaticPartyMemberMapMarkerModel : StaticMapMarkerModel, IPartyMapMarkerModel
	{
		[CompilerGenerated]
		private readonly int _003CPartyIndex_003Ek__BackingField;

		public int PartyIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CPartyIndex_003Ek__BackingField;
			}
		}

		public StaticPartyMemberMapMarkerModel(Vector3 position, MapMarkerType markerType, int partyIndex)
			: base(default(Vector3), MapMarkerType.Player)
		{
		}//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)

	}
}
