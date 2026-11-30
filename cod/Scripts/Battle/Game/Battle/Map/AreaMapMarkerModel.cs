using System.Runtime.CompilerServices;
using Game.Global.Character;
using Models.Models.PositionModel;
using UnityEngine;

namespace Game.Battle.Map
{
	public class AreaMapMarkerModel : IMapMarkerModel
	{
		private readonly IPositionModel _positionModel;

		[CompilerGenerated]
		private readonly MapMarkerType _003CMarkerType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector2 _003CSize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IRotationModel _003CRotationModel_003Ek__BackingField;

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

		public Vector2 Size
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _003CSize_003Ek__BackingField;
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

		public AreaMapMarkerModel(IPositionModel positionModel, IRotationModel rotationModel, MapMarkerType markerType, Vector2 size)
		{
		}
	}
}
