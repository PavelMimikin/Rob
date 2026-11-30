using System.Numerics;
using Game.Battle.EntityModel.BreakableColliderSet;
using Models.References.BreakableCollider;
using UnityEngine;

namespace Game.Battle.Entities.BreakableEffect.Models
{
	public class BreakableEffectData
	{
		public int SpatialStructId { get; set; }

		public Transform Transform { get; set; }

		public BreakableColliderView View { get; set; }

		public BreakableEffectViewDescription Description { get; set; }

		public bool WasHit { get; set; }

		public Vector3 HitLocalPosition { get; set; }

		public Vector3 HitLocalDirection { get; set; }

		public BreakableColliderHitTypeDescription HitType { get; set; }
	}
}
