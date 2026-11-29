using System.Collections.Generic;

namespace Game.Battle.EntityModel.BattleCharacter.Hit;

public class TickListDataModel<T>
{
	private readonly List<T> _elems;

	public long TickIndex { get; private set; }

	public List<T> Elems => null;

	public void Add(long tickIndex, T val)
	{
	}

	private void Clear(long tickIndex)
	{
	}

	public void Clear()
	{
	}
}
