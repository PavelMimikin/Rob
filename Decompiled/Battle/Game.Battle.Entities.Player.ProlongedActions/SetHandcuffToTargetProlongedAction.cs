using Models.Models.ArrestTarget;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Player.ProlongedActions;

public class SetHandcuffToTargetProlongedAction : IProlongedAction
{
	private readonly ArrestTargetModel _model;

	public LocalizedString Label { get; }

	public bool IsActive => false;

	public long EndTs => 0L;

	public long Duration => 0L;

	public SetHandcuffToTargetProlongedAction(ArrestTargetModel model, LocalizedString label)
	{
	}
}
