using Game.Global.Character;

namespace Game.Battle.Map
{
	public interface IMovableMapMarkerModel : IMapMarkerModel
	{
		IRotationModel RotationModel { get; }

		bool IsRad { get; }
	}
}
