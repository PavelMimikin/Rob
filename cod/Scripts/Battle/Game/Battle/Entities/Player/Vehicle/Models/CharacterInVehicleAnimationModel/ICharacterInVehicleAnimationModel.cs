namespace Game.Battle.Entities.Player.Vehicle.Models.CharacterInVehicleAnimationModel
{
	public interface ICharacterInVehicleAnimationModel
	{
		void OnVehicleEnter(bool hasAnim);

		void OnVehicleLeave();

		void OnUpdate();
	}
}
