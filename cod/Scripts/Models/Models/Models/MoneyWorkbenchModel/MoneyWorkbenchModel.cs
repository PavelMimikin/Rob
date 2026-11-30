using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Models.Data.Settlement.MoneyWorkbench;
using Models.Models.DescriptionModel;
using Models.Models.MoneyWorkbenchDestroy;
using Models.Models.MoneyWorkbenchInitialize;
using Models.Models.MoneyWorkbenchUpgrades;
using Models.References.MoneyWorkbench;

namespace Models.Models.MoneyWorkbenchModel
{
	public class MoneyWorkbenchModel : IMoneyWorkbenchModel
	{
		private readonly MoneyWorkbenchData _data;

		private readonly IPrimitiveData<bool> _isLaunderingCableBroken;

		[CompilerGenerated]
		private readonly DescriptionModel<LocationMoneyWorkbenchDescription> _003CDescriptionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MoneyWorkbenchDestroyModel _003CDestroyModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MoneyWorkbenchInitializeModel _003CInitializeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MoneyWorkbenchUpgradesModel _003CUpgradesModel_003Ek__BackingField;

		public DescriptionModel<LocationMoneyWorkbenchDescription> DescriptionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDescriptionModel_003Ek__BackingField;
			}
		}

		public MoneyWorkbenchDestroyModel DestroyModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDestroyModel_003Ek__BackingField;
			}
		}

		public MoneyWorkbenchInitializeModel InitializeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInitializeModel_003Ek__BackingField;
			}
		}

		public MoneyWorkbenchUpgradesModel UpgradesModel
		{
			[CompilerGenerated]
			get
			{
				return _003CUpgradesModel_003Ek__BackingField;
			}
		}

		public int DirtyAmount
		{
			get
			{
				return 0;
			}
		}

		public int CleanAmount
		{
			get
			{
				return 0;
			}
		}

		public long LastTickTs
		{
			get
			{
				return 0L;
			}
		}

		public bool IsLaunderingActive
		{
			get
			{
				return false;
			}
		}

		public int PoopPileCount
		{
			get
			{
				return 0;
			}
		}

		public bool HasPoopPile
		{
			get
			{
				return false;
			}
		}

		public bool IsLaunderingCableBroken
		{
			get
			{
				return false;
			}
		}

		public MoneyWorkbenchModel(MoneyWorkbenchData data, IPrimitiveData<bool> isLaunderingCableBroken)
		{
		}

		public void Set(int dirtyAmount, int cleanAmount, long lastTickTs)
		{
		}

		public void Clear()
		{
		}

		public bool CheckTakeDirty()
		{
			return false;
		}

		public void TakeDirty(int amount)
		{
		}

		public void StartLaundering(long now)
		{
		}

		public void StopLaundering(int dirtyAmount, int cleanAmount, long lastTickTs)
		{
		}

		public bool HasPooped(long publicId)
		{
			return false;
		}

		public void Poop(long publicId)
		{
		}

		public void ClearPoopPile()
		{
		}
	}
}
