using System.Collections.Generic;

namespace Game.Battle.EntityModel.Player;

public class ReceivedDamageModel
{
	public readonly Queue<(long tick, DamageType DamageType, DamageSource source)> Ticks;

	public long LastUsedTick { get; set; }
}
