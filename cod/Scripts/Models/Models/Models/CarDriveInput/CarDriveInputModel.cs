namespace Models.Models.CarDriveInput
{
	public class CarDriveInputModel
	{
		public bool IsAccelerationForward { get; set; }

		public bool IsAccelerationBackward { get; set; }

		public bool IsAcceleration { get; set; }

		public bool IsBrakeForward { get; set; }

		public bool IsBrakeBackward { get; set; }

		public bool IsBrake { get; set; }

		public bool IsNoInputZ { get; set; }

		public bool CarDriverLookAtRearviewMirror { get; set; }

		public long CarDriverLookCurrentStateEndTs { get; set; }
	}
}
