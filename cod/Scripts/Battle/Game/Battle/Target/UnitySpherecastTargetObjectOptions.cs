using System;
using Game.Targets;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Target
{
	[Serializable]
	public class UnitySpherecastTargetObjectOptions : UnityTargetObjectOptions
	{
		public UnitySpherecastTargetObjectOptions(int entityId, LocalizedString targetName, Transform interactPosition, OptionsType byEntity, RaycastTargetOptions raycastTargetOptions, Collider[] colliders, float distance)
			: base(0, null, null, OptionsType.ByDistance, default(RaycastTargetOptions), null, 0f)
		{
		}

		public override ITargetObject Build(int entityId, TargetHintObject targetHintObject)
		{
			return null;
		}

		public override ITargetObject Build(TargetHintObject targetHintObject)
		{
			return null;
		}
	}
}
