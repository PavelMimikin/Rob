using System.Runtime.CompilerServices;
using Models.Data;
using Models.Models.InventoryModel;
using Models.References.Character;
using Models.Replication.ReplicateDataSerializer;

namespace Models.Models.InventoryBackup
{
	public class InventoryBackupModel
	{
		private readonly InventoryItemsData _data;

		private readonly IReplicateDataSerializer _dataSerializer;

		[CompilerGenerated]
		private readonly IInventoryModel _003CInventoryModel_003Ek__BackingField;

		public bool HasBackup { get; private set; }

		public IInventoryModel InventoryModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryModel_003Ek__BackingField;
			}
		}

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
}
