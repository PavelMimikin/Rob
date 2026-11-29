using Models.Data;
using Models.Models.InventoryModel;
using Models.References.Character;
using Models.Replication.ReplicateDataSerializer;

namespace Models.Models.InventoryBackup;

public class InventoryBackupModel
{
	private readonly InventoryItemsData _data;

	private readonly IReplicateDataSerializer _dataSerializer;

	public bool HasBackup { get; private set; }

	public IInventoryModel InventoryModel { get; }

	public InventoryBackupModel(BattleCharacterConfig config)
	{
	}

	public byte[] GetData()
	{
		return null;
	}

	public void Set(byte[] data)
	{
	}

	public void Unset()
	{
	}
}
