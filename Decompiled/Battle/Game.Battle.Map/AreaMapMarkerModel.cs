using System.Runtime.CompilerServices;
using Game.Global.Character;
using Models.Models.PositionModel;
using UnityEngine;

namespace Game.Battle.Map;

public class AreaMapMarkerModel : IMapMarkerModel
{
	private readonly IPositionModel _positionModel;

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

	public Vector2 Size
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public IRotationModel RotationModel { get; }

	public AreaMapMarkerModel(IPositionModel positionModel, IRotationModel rotationModel, MapMarkerType markerType, Vector2 size)
	{
	}
}
