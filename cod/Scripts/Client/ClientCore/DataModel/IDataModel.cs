using ClientCore.DataBackups;
using ClientCore.DataTickModel;
using Framework.Core.BinaryStream;
using Framework.Replication.Data;

namespace ClientCore.DataModel
{
	public interface IDataModel
	{
		IData Data { get; }

		IDataBackups DataBackups { get; }

		IDataTickModel DataTickModel { get; }

		bool IsPredictable { get; }

		bool IsSimulated { get; }

		void SetPredictable(bool value);

		void From(IBinaryReadStream stream, long tickIndex);

		void Update(IBinaryReadStream stream, bool hasUpdate, long fromTickIndex, long toTickIndex, bool forceRevert = false);

		void UpdateBackups(long newBackupTickIndex, long oldBackupTickIndex);

		void Revert(long tickIndex);

		void Clear();
	}
}
