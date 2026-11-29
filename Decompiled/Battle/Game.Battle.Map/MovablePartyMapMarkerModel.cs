using Game.Global.Character;
using Models.Models.PositionModel;

namespace Game.Battle.Map;

public class MovablePartyMapMarkerModel : MovableMapMarkerModel, IPartyMapMarkerModel
{
	public int PartyIndex { get; }

	public MovablePartyMapMarkerModel(MapMarkerType markerType, IPositionModel movementModel, IRotationModel rotationModel, bool isRad, int partyIndex)
		: base(MapMarkerType.Player, null, null, isRad: false)
	{
	}
}
