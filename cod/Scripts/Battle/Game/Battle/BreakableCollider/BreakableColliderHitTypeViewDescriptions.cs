using System.Collections.Generic;
using Core;
using Game.Battle.Entities.BreakableEffect;
using Models.References.BreakableCollider;
using UnityEngine;

namespace Game.Battle.BreakableCollider
{
	public class BreakableColliderHitTypeViewDescriptions : ViewDescriptions<BreakableColliderHitTypeDescription, BreakableColliderHitTypeViewDescription>
	{
		[SerializeField]
		private List<BreakableColliderItemViewDescription> _customViewDescriptions;

		private readonly Dictionary<string, BreakableColliderItemViewDescription> _customViewDescriptionsDictionary;

		[SerializeField]
		private List<BreakableEffectItemViewDescription> _customEffects;

		private readonly Dictionary<string, BreakableEffectItemViewDescription> _customEffectsDictionary;

		public BreakableColliderHitTypeViewDescription GetBreakableColliderHitTypeViewDescription(BreakableColliderDescription breakableColliderDescription, BreakableColliderHitTypeDescription breakableColliderHitTypeDescription)
		{
			return null;
		}

		public BreakableColliderHitTypeViewDescription GetBreakableEffectHitTypeViewDescription(BreakableEffectViewDescription breakableEffectViewDescription, BreakableColliderHitTypeDescription breakableColliderHitTypeDescription)
		{
			return null;
		}

		protected override void AfterDeserialize()
		{
		}
	}
}
