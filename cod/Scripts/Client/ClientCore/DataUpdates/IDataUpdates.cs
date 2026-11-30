using ClientCore.DataUpdate;
using Framework.Replication.Data;

namespace ClientCore.DataUpdates
{
	public interface IDataUpdates
	{
		void Add(long tickIndex, IDataUpdate dataUpdate);

		void Apply(IData data, long tickIndex);

		void Clear();
	}
}
