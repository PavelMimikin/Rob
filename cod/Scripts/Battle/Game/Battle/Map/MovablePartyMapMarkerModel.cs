using System.Runtime.CompilerServices;
using Game.Global.Character;
using Models.Models.PositionModel;

namespace Game.Battle.Map
{
	public class MovablePartyMapMarkerModel : MovableMapMarkerModel, IPartyMapMarkerModel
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

		public MovablePartyMapMarkerModel(MapMarkerType markerType, IPositionModel movementModel, IRotationModel rotationModel, bool isRad, int partyIndex)
			: base(MapMarkerType.Player, null, null, false)
		{
		}
	}
}
