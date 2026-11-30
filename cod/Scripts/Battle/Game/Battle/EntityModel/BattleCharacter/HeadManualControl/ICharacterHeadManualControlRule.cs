using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.HeadManualControl
{
	public interface ICharacterHeadManualControlRule
	{
		void Update(Transform boneTransform, Quaternion constraintRotation, Quaternion lookRotation, float weight);
	}
}
