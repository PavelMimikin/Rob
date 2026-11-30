using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Ui.HUD.Compass
{
	public sealed class CompassPartyMarkerModel : CompassMarkerModel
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

		public CompassPartyMarkerModel(Vector3 worldPosition, int partyIndex)
		{
		}
	}
}
