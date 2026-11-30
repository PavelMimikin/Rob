using System.Collections.Generic;
using Models.References.Character;
using Models.References.Character.Customizer;
using UnityEngine;

namespace Game.Global.CharacterAnimation.ViewDescriptions
{
	[CreateAssetMenu(fileName = "CharacterAnimatorControllerViewDescriptions", menuName = "ScriptableObjects/ViewDescription/CharacterAnimatorControllerViewDescriptions")]
	public class CharacterAnimatorControllerViewDescriptions : ScriptableObject
	{
		[SerializeField]
		private AnimatorControllerReference[] _male;

		[SerializeField]
		private AnimatorControllerReference[] _female;

		public IReadOnlyList<AnimatorControllerReference> Get(CharacterSexDescription sex)
		{
			return null;
		}

		public RuntimeAnimatorController Get(CharacterSexDescription sex, BattleCharacterAnimatorLayerDescription layer)
		{
			return null;
		}
	}
}
