using Core.Updater;
using Game.Global.Character;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.Rotation
{
	public class CharacterLookRotationViewUpdater : IUpdater
	{
		private readonly CharacterRotationModel _rotationModel;

		private readonly Transform _transform;

		public CharacterLookRotationViewUpdater(Transform transform, CharacterRotationModel rotationModel)
		{
		}

		public void Update()
		{
		}
	}
}
