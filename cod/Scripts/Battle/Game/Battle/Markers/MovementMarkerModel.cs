using System.Runtime.CompilerServices;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using UnityEngine;

namespace Game.Battle.Markers
{
	public class MovementMarkerModel : IMarkerModel
	{
		[CompilerGenerated]
		private readonly Marker _003CMarker_003Ek__BackingField;

		private readonly SetMovementModel _movementModel;

		public Marker Marker
		{
			[CompilerGenerated]
			get
			{
				return _003CMarker_003Ek__BackingField;
			}
		}

		public Vector3 Position
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
		}

		public bool ForceRemove { get; set; }

		public bool Loop
		{
			get
			{
				return false;
			}
		}

		public MovementMarkerModel(Marker marker, SetMovementModel movementModel)
		{
		}
	}
}
