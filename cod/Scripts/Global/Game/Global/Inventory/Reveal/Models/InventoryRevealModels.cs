using System.Runtime.CompilerServices;
using Framework.Replication.Data.List;
using Game.Global.PlayerPrefsFile;

namespace Game.Global.Inventory.Reveal.Models
{
	public class InventoryRevealModels
	{
		[CompilerGenerated]
		private static readonly IRevealContainerModel _003CDummy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryRevealModel _003CPermanent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryRevealModel _003CTemporary_003Ek__BackingField;

		public static IRevealContainerModel Dummy
		{
			[CompilerGenerated]
			get
			{
				return _003CDummy_003Ek__BackingField;
			}
		}

		public InventoryRevealModel Permanent
		{
			[CompilerGenerated]
			get
			{
				return _003CPermanent_003Ek__BackingField;
			}
		}

		public InventoryRevealModel Temporary
		{
			[CompilerGenerated]
			get
			{
				return _003CTemporary_003Ek__BackingField;
			}
		}

		public bool IsLoaded { get; private set; }

		public void Save(ListData<RevealContainerPrefsData> listData)
		{
		}

		public void TryLoad(ListData<RevealContainerPrefsData> listData)
		{
		}
	}
}
