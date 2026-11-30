namespace Models.Models.RotationModel
{
	public interface IRotationModel
	{
		float Rx { get; }

		float Ry { get; }

		float Rz { get; }

		float Pitch { get; set; }

		float Yaw { get; set; }

		float Roll { get; set; }
	}
}
