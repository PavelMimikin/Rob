namespace Game.Battle.EntityModel.Player.Rotation
{
	public class PlayerTurningModel
	{
		public long StartTs { get; set; }

		public bool IsLeftSide { get; set; }

		public float OriginYaw { get; set; }

		public void Stop()
		{
		}
	}
}
