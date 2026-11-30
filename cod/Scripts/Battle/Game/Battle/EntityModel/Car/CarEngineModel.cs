namespace Game.Battle.EntityModel.Car
{
	public class CarEngineModel
	{
		public bool IsOn { get; set; }

		public long StartEngineTs { get; set; }

		public long FinishStartingEngineTs { get; set; }

		public int CurrentGear { get; set; }

		public bool GearShift { get; set; }

		public int RPM { get; set; }

		public int RoundSpeed { get; set; }

		public float Speed { get; set; }

		public float Power { get; set; }

		public int HandBreak { get; set; }

		public float TimePastFromMaxSpeed { get; set; }

		public bool IsHandBreak
		{
			get
			{
				return false;
			}
		}

		public bool IsForward
		{
			get
			{
				return false;
			}
		}

		public bool IsBackward
		{
			get
			{
				return false;
			}
		}
	}
}
