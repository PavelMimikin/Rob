using System;
using Game.Battle.EntityModel.BreakableColliderSet;
using UnityEngine;

namespace Game.Battle.Entities.BreakableEffect.Views
{
	[Serializable]
	public class LocationBreakableEffect
	{
		[SerializeField]
		public BreakableColliderView View;

		[SerializeField]
		public BreakableEffectViewDescription BreakableEffectViewDescription;
	}
}
