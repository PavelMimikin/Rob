using Game.Battle.EntityModel.BattleCharacter.Movement;
using UnityEngine;

namespace Game.Battle.Markers;

public class MovementMarkerModel : IMarkerModel
{
	private readonly SetMovementModel _movementModel;

	public Marker Marker { get; }

	public Vector3 Position
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public bool ForceRemove { get; set; }

	public bool Loop => false;

	public MovementMarkerModel(Marker marker, SetMovementModel movementModel)
	{
	}
}
