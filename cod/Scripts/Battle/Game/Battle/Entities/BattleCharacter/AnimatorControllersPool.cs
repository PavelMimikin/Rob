using System;
using System.Collections.Generic;
using Game.Global.CharacterAnimation.ViewDescriptions;
using Models.References.Character;
using UnityEngine;
using UnityEngine.Pool;

namespace Game.Battle.Entities.BattleCharacter
{
	public class AnimatorControllersPool : IDisposable
	{
		private readonly Dictionary<BattleCharacterAnimatorLayerDescription, RuntimeAnimatorController> _dictionary;

		private readonly ObjectPool<AnimatorOverrideController> _unarmedPool;

		private readonly List<KeyValuePair<AnimationClip, AnimationClip>> _overridesBuffer;

		private readonly List<KeyValuePair<AnimationClip, AnimationClip>> _unarmedBaseOverrides;

		public Dictionary<BattleCharacterAnimatorLayerDescription, RuntimeAnimatorController> Controllers
		{
			get
			{
				return null;
			}
		}

		public AnimatorControllersPool(IReadOnlyList<AnimatorControllerReference> animatorControllers)
		{
		}

		public AnimatorOverrideController TakeUnarmed()
		{
			return null;
		}

		public void ReleaseUnarmed(AnimatorOverrideController controller)
		{
		}

		public void Dispose()
		{
		}

		private AnimatorOverrideController Create()
		{
			return null;
		}

		private void Release(AnimatorOverrideController controller)
		{
		}
	}
}
