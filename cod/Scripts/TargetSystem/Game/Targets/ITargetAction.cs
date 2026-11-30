using System;

namespace Game.Targets
{
	public interface ITargetAction
	{
		Action Action { get; }

		int Priority { get; set; }
	}
}
