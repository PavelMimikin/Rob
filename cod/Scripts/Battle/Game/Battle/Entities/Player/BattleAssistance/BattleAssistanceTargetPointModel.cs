using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Entities.Player.BattleAssistance
{
	public class BattleAssistanceTargetPointModel
	{
		[CompilerGenerated]
		private readonly TargetPointRange? _003CRangeType_003Ek__BackingField;

		private readonly Transform _transform;

		public float DistanceFromScreenCenter { get; set; }

		public bool IsInRange { get; set; }

		public bool IsInScreenCircle { get; set; }

		public bool IsReachableByRaycast { get; set; }

		public TargetPointRange? RangeType
		{
			[CompilerGenerated]
			get
			{
				return _003CRangeType_003Ek__BackingField;
			}
		}

		public Vector3 WorldPosition
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
		}

		public BattleAssistanceTargetPointModel(Transform transform, TargetPointRange? range = null)
		{
		}

		public void Reset()
		{
		}
	}
}
