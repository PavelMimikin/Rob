using Models.Models.BecomeRobber;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Player.ProlongedActions;

public class BecomeRobberProlongedAction : IProlongedAction
{
	private readonly BecomeRobberModel _model;

	public LocalizedString Label { get; }

	public bool IsActive => false;

	public long EndTs => 0L;

	public long Duration => 0L;

	public BecomeRobberProlongedAction(BecomeRobberModel model, LocalizedString label)
	{
	}
}
