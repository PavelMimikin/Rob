using Framework.Replication.Data;

namespace ClientCore.DataUpdate
{
	public interface IDataUpdate
	{
		void Apply(IData data);
	}
}
