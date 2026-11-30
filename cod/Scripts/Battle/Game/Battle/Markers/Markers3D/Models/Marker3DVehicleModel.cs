using System.Runtime.CompilerServices;
using Game.Battle.Map;
using Game.Battle.Markers.Components;
using UnityEngine;

namespace Game.Battle.Markers.Markers3D.Models
{
	public sealed class Marker3DVehicleModel : Marker3DModel
	{
		[CompilerGenerated]
		private readonly FlagComponent _003CIsPlayerInParty_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PartyMemberComponent _003CPartyMember_003Ek__BackingField;

		public FlagComponent IsPlayerInParty
		{
			[CompilerGenerated]
			get
			{
				return _003CIsPlayerInParty_003Ek__BackingField;
			}
		}

		public PartyMemberComponent PartyMember
		{
			[CompilerGenerated]
			get
			{
				return _003CPartyMember_003Ek__BackingField;
			}
		}

		public Marker3DVehicleModel(MapMarkerType markerType, Vector3 position)
			: base(MapMarkerType.Player, default(Vector3))
		{
		}//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)

	}
}
