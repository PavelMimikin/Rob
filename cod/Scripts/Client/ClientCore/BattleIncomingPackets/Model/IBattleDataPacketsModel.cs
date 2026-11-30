using System.Collections.Generic;

namespace ClientCore.BattleIncomingPackets.Model
{
	public interface IBattleDataPacketsModel<T>
	{
		void AddWhole(T item, long tick);

		void AddDiff(long currentTick, T item, long fromTick, long toTick);

		void GetPackets(List<T> result);

		void CleanUp(long currentTick);
	}
}
