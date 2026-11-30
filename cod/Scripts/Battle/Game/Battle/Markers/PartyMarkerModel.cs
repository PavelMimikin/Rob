using System.Runtime.CompilerServices;
using Game.Battle.Map;
using UnityEngine;

namespace Game.Battle.Markers
{
	public class PartyMarkerModel : IMarkerModel, IPartyMapMarkerModel
	{
		[CompilerGenerated]
		private readonly int _003CPartyIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Marker _003CMarker_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		public int PartyIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CPartyIndex_003Ek__BackingField;
			}
		}

		public Marker Marker
		{
			[CompilerGenerated]
			get
			{
				return _003CMarker_003Ek__BackingField;
			}
		}

		public Vector3 Position
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _003CPosition_003Ek__BackingField;
			}
		}

		public bool ForceRemove { get; set; }

		public bool Loop
		{
			get
			{
				return false;
			}
		}

		public PartyMarkerModel(Marker marker, Vector3 position, int partyIndex)
		{
		}
	}
}
