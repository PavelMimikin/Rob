using Framework.Core.Now;

namespace Game.Battle.Entities.Player.Models
{
	public class ClientCooldownModel
	{
		private readonly ISetNow _now;

		private long _cooldownOverTs;

		public ClientCooldownModel(ISetNow now)
		{
		}

		public bool InProcess()
		{
			return false;
		}

		public void SetDuration(long duration)
		{
		}
	}
}
