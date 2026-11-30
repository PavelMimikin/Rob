using System;
using System.Collections.Generic;
using Game.Global.CharacterAnimation.ViewDescriptions;
using Models.References.Character.Customizer;

namespace Game.Battle.Entities.BattleCharacter
{
	public class CharacterAnimatorControllersPools : IDisposable
	{
		private readonly CharacterAnimatorControllerViewDescriptions _viewDescriptions;

		private readonly Dictionary<CharacterSexDescription, AnimatorControllersPool> _pools;

		public AnimatorControllersPool this[CharacterSexDescription sex]
		{
			get
			{
				return null;
			}
		}

		public CharacterAnimatorControllersPools(CharacterAnimatorControllerViewDescriptions viewDescriptions)
		{
		}

		public void Dispose()
		{
		}
	}
}
