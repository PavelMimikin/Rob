using System.Numerics;

namespace Models.Messages
{
	public class BotMoveDirectionInput
	{
		public Vector2 Input { get; set; }

		public long Time { get; set; }

		public BotMoveDirectionInput(Vector2 input, long time)
		{
		}
	}
}
