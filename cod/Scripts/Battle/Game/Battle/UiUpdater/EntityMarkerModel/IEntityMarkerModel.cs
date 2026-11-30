using Game.Global.Character;
using Models.Models.PositionModel;

namespace Game.Battle.UiUpdater.EntityMarkerModel
{
	public interface IEntityMarkerModel
	{
		bool IsVisible { get; }

		IPositionModel Position { get; }

		IRotationModel Rotation { get; }

		void UpdateTransform();
	}
}
