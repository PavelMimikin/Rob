using UnityEngine.Localization;

namespace Game.Battle.Entities.Player.ProlongedActions;

public interface IProlongedAction
{
	bool IsActive { get; }

	long EndTs { get; }

	long Duration { get; }

	LocalizedString Label { get; }

	bool UsePredictExtraTime => false;

	bool IsShowAim => false;
}
