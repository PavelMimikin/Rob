using Game.Global.Character;
using Models.Models.PositionModel;
using UnityEngine;

namespace Game.Battle.Map;

public class MovableMapMarkerModel : IMovableMapMarkerModel, IMapMarkerModel
{
	public Vector3 Position
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public MapMarkerType MarkerType { get; }

	public IRotationModel RotationModel { get; }

	public bool IsRad { get; }

	private IPositionModel MovementModel { get; }

	public MovableMapMarkerModel(MapMarkerType markerType, IPositionModel movementModel, IRotationModel rotationModel, bool isRad)
	{
	}
}
