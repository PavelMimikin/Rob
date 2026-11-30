namespace Models.Models.CharacterExit
{
	public class CharacterExitModel
	{
		public bool IsExitUsed { get; set; }

		public int VehicleId { get; set; }

		public bool IsExitWithVehicle
		{
			get
			{
				return false;
			}
		}
	}
}
