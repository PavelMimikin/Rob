using Framework.Replication.Data;

namespace Models.Models.DataCollection
{
	public interface IDataCollection
	{
		IData this[int id] { get; }

		void Add(int id, IData data);

		bool Remove(int id);

		bool Contains(int id);

		bool TryGetData(int id, out IData data);
	}
}
