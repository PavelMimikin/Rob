using System;
using Models.MathUtils;
using UnityEngine;

namespace Game.Battle.Entities.BreakableEffect.Views
{
	[Serializable]
	public class LocationBreakableEffectsSet
	{
		[SerializeField]
		public LocationBreakableEffect[] LocationBreakableEffects;

		[SerializeField]
		private Vector3 ResetZoneMin;

		[SerializeField]
		private Vector3 ResetZoneMax;

		public AABB ResetZoneAabb
		{
			get
			{
				return default(AABB);
			}
			set
			{
			}
		}
	}
}
