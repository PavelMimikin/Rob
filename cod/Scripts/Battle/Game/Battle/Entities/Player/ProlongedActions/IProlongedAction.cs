using UnityEngine.Localization;

namespace Game.Battle.Entities.Player.ProlongedActions
{
	public interface IProlongedAction
	{
		bool IsActive { get; }

		long EndTs { get; }

		long Duration { get; }

		LocalizedString Label { get; }

		bool UsePredictExtraTime
		{
			get
			{
				return false;
			}
		}

		bool IsShowAim
		{
			get
			{
				return false;
			}
		}
	}
}
