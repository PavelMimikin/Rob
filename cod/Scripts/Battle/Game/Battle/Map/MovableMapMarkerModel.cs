using System.Runtime.CompilerServices;
using Game.Global.Character;
using Models.Models.PositionModel;
using UnityEngine;

namespace Game.Battle.Map
{
	public class MovableMapMarkerModel : IMovableMapMarkerModel, IMapMarkerModel
	{
		[CompilerGenerated]
		private readonly MapMarkerType _003CMarkerType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IRotationModel _003CRotationModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsRad_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPositionModel _003CMovementModel_003Ek__BackingField;

		public Vector3 Position
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
		}

		public MapMarkerType MarkerType
		{
			[CompilerGenerated]
			get
			{
				return _003CMarkerType_003Ek__BackingField;
			}
		}

		public IRotationModel RotationModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRotationModel_003Ek__BackingField;
			}
		}

		public bool IsRad
		{
			[CompilerGenerated]
			get
			{
				return _003CIsRad_003Ek__BackingField;
			}
		}

		private IPositionModel MovementModel
		{
			[CompilerGenerated]
			get
			{
				return _003CMovementModel_003Ek__BackingField;
			}
		}

		public MovableMapMarkerModel(MapMarkerType markerType, IPositionModel movementModel, IRotationModel rotationModel, bool isRad)
		{
		}
	}
}
