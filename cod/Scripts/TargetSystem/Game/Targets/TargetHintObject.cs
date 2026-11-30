using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Targets
{
	public class TargetHintObject
	{
		private readonly Transform[] _hintPositions;

		private readonly Transform _objectTransform;

		public readonly bool HasHint;

		[CompilerGenerated]
		private readonly HashSet<Collider> _003CColliders_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Transform _003CPingMarkerPosition_003Ek__BackingField;

		public HashSet<Collider> Colliders
		{
			[CompilerGenerated]
			get
			{
				return _003CColliders_003Ek__BackingField;
			}
		}

		public Transform PingMarkerPosition
		{
			[CompilerGenerated]
			get
			{
				return _003CPingMarkerPosition_003Ek__BackingField;
			}
		}

		public Vector3 ObjectPosition
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
		}

		public TargetHintObject(HashSet<Collider> colliders, Transform objectTransform, Transform[] hintPositions, Transform pingMarkerPosition)
		{
		}

		public Transform GetHintTransform(Vector3 position)
		{
			return null;
		}

		public Vector3 GetHintPosition(Vector3 position)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}
	}
}
