namespace Models.Models.VehicleExit
{
	public class VehicleExitModel
	{
		public bool IsLocationBorderMarked { get; set; }

		public bool IsForced { get; set; }

		public bool NeedSpawnLoot
		{
			get
			{
				return false;
			}
		}
	}
}
