using Game.Shared;
using Game.Shared.Models.Screens;

namespace Game.Battle.DeathDialog
{
	public class DeathScreenModel : ScreenModel
	{
		public enum DeathType
		{
			Death = 0,
			Arrest = 1,
			Bribe = 2
		}

		public enum ScreenShowState
		{
			Hided = 0,
			Loading = 1,
			Showed = 2,
			Disposed = 3
		}

		public DeathType Type { get; private set; }

		public long CooldownEndTs { get; set; }

		public long SoftAutoRespawnTs { get; set; }

		public long ForceAutoRespawnTs { get; set; }

		public ScreenShowState ShowState { get; set; }

		public ReviveButtonModel[] Buttons { get; set; }

		public ReviveCommand AutoReviveCommand { get; set; }

		public bool NeedClientAutoRespawnMessage { get; set; }

		public bool WithUnitedCooldown { get; set; }

		public bool IsContextOpen { get; set; }

		public bool IsSurrenderedOnDeath { get; set; }

		public long KillerPublicId { get; private set; }

		public string KillerNickname { get; private set; }

		public void SetKiller(long killerPublicId, string killerNickname)
		{
		}

		public void Open(DeathType type)
		{
		}

		public void Clear()
		{
		}
	}
}
