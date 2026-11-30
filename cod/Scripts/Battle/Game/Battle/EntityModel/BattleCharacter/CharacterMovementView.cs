using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class CharacterMovementView : MonoBehaviour
	{
		[SerializeField]
		private Transform _transform;

		public Quaternion GetRotation()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Quaternion);
		}

		public void SetPosition(Vector3 position)
		{
		}

		public void SetRotation(float y, float z = 0f)
		{
		}

		public void SetRotationXYZ(float x, float y, float z)
		{
		}
	}
}
