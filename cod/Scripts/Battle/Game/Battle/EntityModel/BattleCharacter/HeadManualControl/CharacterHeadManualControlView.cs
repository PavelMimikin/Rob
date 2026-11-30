using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.HeadManualControl
{
	public class CharacterHeadManualControlView : MonoBehaviour
	{
		[SerializeField]
		private Transform _neck;

		[SerializeField]
		private Transform _head;

		[SerializeField]
		private Transform _spineTopBone;

		[SerializeField]
		private Vector3 _spineTopForward;

		private ICharacterHeadManualControlRule _neckControlRule;

		private ICharacterHeadManualControlRule _headControlRule;

		private Quaternion _spineForwardOffset;

		private Quaternion _lookRotation;

		private float _deformationWeight;

		private void Awake()
		{
		}

		private void OnValidate()
		{
		}

		public void SetRules(ICharacterHeadManualControlRule neckControlRule, ICharacterHeadManualControlRule headControlRule)
		{
		}

		public void SetLookRotation([In][IsReadOnly] ref Quaternion lookRotation)
		{
		}

		public void SetDeformationWeight(float deformationWeight)
		{
		}

		public void ManualUpdate()
		{
		}
	}
}
