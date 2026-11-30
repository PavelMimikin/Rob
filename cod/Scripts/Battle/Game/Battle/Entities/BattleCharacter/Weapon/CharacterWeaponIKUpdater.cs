using Game.Battle.Entities.BattleCharacter.Weapon.Models;
using Game.Battle.EntityModel.BattleCharacter.Weapon;
using IK;

namespace Game.Battle.Entities.BattleCharacter.Weapon
{
	public class CharacterWeaponIKUpdater : LODUpdater
	{
		private readonly SelectedWeaponModel _selectedWeaponModel;

		private readonly LimbIKView _rightHandIK;

		private readonly LimbIKView _leftHandIK;

		private readonly PoseIKView _armedPose;

		private readonly PoseIKView _leftElbowPose;

		private readonly PoseIKView _leftWristPose;

		private readonly IWeightedImpact _magazineView;

		public CharacterWeaponIKUpdater(CharacterWithWeaponAnimationView withWeaponAnimationView, SelectedWeaponModel selectedWeaponModel)
		{
		}

		protected override void InnerUpdate()
		{
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerStop()
		{
		}
	}
}
