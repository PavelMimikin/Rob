namespace Game.Global.Character
{
	public interface IRotationModel
	{
		float Yaw { get; set; }

		float Pitch { get; set; }

		float Roll { get; set; }
	}
}
