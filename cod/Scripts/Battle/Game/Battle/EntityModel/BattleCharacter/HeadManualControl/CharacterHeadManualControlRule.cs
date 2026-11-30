using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.HeadManualControl
{
	public abstract class CharacterHeadManualControlRule : ICharacterHeadManualControlRule
	{
		public abstract void Update(Transform boneTransform, Quaternion constraintRotation, Quaternion lookRotation, float weight);
	}
}
