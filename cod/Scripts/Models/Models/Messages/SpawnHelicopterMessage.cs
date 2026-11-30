namespace Models.Messages
{
	public class SpawnHelicopterMessage : SpawnVehicleMessage
	{
		public override string Type
		{
			get
			{
				return null;
			}
		}

		public SpawnHelicopterMessage(int entityId)
			: base(0)
		{
		}

		public SpawnHelicopterMessage()
			: base(0)
		{
		}
	}
}
