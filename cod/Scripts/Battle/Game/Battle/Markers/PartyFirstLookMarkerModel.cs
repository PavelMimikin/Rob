using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Game.Battle.Map;
using UnityEngine;

namespace Game.Battle.Markers
{
	public class PartyFirstLookMarkerModel : IMarkerModel, IFirstLookMarkerModel, IPartyMapMarkerModel
	{
		private readonly HashSet<Collider> _targetColliders;

		[CompilerGenerated]
		private readonly Marker _003CMarker_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.HashSet<Collider> _003CTargetColliders_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CRaycastLength_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CPartyIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CStartTs_003Ek__BackingField;

		private Vector3 _lastTargetColliderPosition;

		public Marker Marker
		{
			[CompilerGenerated]
			get
			{
				return _003CMarker_003Ek__BackingField;
			}
		}

		public Vector3 Position { get; set; }

		public bool ForceRemove { get; set; }

		public ReadOnly.HashSet<Collider> TargetColliders
		{
			[CompilerGenerated]
			get
			{
				return _003CTargetColliders_003Ek__BackingField;
			}
		}

		public Vector3 TargetColliderPosition
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
		}

		public float RaycastLength
		{
			[CompilerGenerated]
			get
			{
				return _003CRaycastLength_003Ek__BackingField;
			}
		}

		public bool HasSeenMarker { get; set; }

		public int PartyIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CPartyIndex_003Ek__BackingField;
			}
		}

		public long StartTs
		{
			[CompilerGenerated]
			get
			{
				return _003CStartTs_003Ek__BackingField;
			}
		}

		public bool UseGlowAnimation
		{
			get
			{
				return false;
			}
		}

		public bool Loop
		{
			get
			{
				return false;
			}
		}

		public PartyFirstLookMarkerModel(Marker marker, Vector3 position, HashSet<Collider> targetColliders, float raycastLength, int partyIndex, long startTs)
		{
		}
	}
}
