using System;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.Soaking
{
	[Serializable]
	public class SoakingBoundsView
	{
		[SerializeField]
		private SphereCollider[] _bodyBoundaryReferenceColliders;

		[SerializeField]
		private SphereCollider _headBoundaryReferenceCollider;

		public Bounds CalculateBodyBounds()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Bounds);
		}

		public Bounds CalculateHeadBounds()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Bounds);
		}
	}
}
