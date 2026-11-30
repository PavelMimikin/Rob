using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.Rotation
{
	public class CharacterTorsoDeformationView : MonoBehaviour
	{
		[SerializeField]
		private Transform _root;

		[SerializeField]
		private Transform _spine2;

		[SerializeField]
		private Transform _spine3;

		private Quaternion _deformation2;

		private Quaternion _deformation3;

		public void SetSpineDeformations(Quaternion deformation2, Quaternion deformation3)
		{
		}

		private void ApplySpineDeformations()
		{
		}

		public void ManualUpdate()
		{
		}
	}
}
