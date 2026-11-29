using References.Attributes;

namespace Models.References.ClanBattle;

[BinarySerializable]
public class ClanBattlePhaseTimesConfig
{
	public long PreparationTime { get; }

	public long ProcessTime { get; }

	public long CompletionTime { get; }

	public long TotalTime { get; }

	public ClanBattlePhaseTimesConfig(long preparationTime, long processTime, long completionTime)
	{
	}

	public long GetPhaseDurationTime(ClanBattlePhaseDescription phase)
	{
		return 0L;
	}
}
