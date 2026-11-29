using ClientCore.DataBackups;
using ClientCore.DataTickModel;
using Framework.Core.BinaryStream;
using Framework.Replication.Data;
using Framework.Replication.Serializer.Binary.Read;
using Framework.Replication.Serializer.Binary.Write;

namespace ClientCore.DataModel;

public class DataModel : IDataModel
{
	private readonly IReadBinarySerializer _fromSerializer;

	private readonly IReadBinarySerializer _updateSerializer;

	private readonly bool _isSimulatedData;

	private readonly ClientCore.DataTickModel.DataTickModel _dataTickModel;

	private bool _isUpdatedAfterLastBackup;

	public IData Data { get; }

	public IDataBackups DataBackups { get; }

	public IDataTickModel DataTickModel => null;

	public bool IsPredictable { get; private set; }

	public bool IsSimulated => false;

	public DataModel(IData data, IReadBinarySerializer fromSerializer, IReadBinarySerializer updateSerializer, IWriteBinarySerializer writeSerializer, IPooledBinaryWriteStream writeStream, bool isPredictable)
	{
	}

	public void SetPredictable(bool value)
	{
	}

	public void From(IBinaryReadStream stream, long tickIndex)
	{
	}

	public void Update(IBinaryReadStream stream, bool hasUpdate, long fromTickIndex, long toTickIndex, bool forceRevert = false)
	{
	}

	public void UpdateBackups(long newBackupTickIndex, long oldBackupTickIndex)
	{
	}

	public void Revert(long tickIndex)
	{
	}

	public void Clear()
	{
	}
}
