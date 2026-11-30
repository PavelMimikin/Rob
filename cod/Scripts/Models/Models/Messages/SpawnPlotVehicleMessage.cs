namespace Models.Messages
{
	public class SpawnPlotVehicleMessage : SpawnVehicleMessage
	{
		public override string Type
		{
			get
			{
				return null;
			}
		}

		public SpawnPlotVehicleMessage(int entityId)
			: base(0)
		{
		}

		public SpawnPlotVehicleMessage()
			: base(0)
		{
		}
	}
}
