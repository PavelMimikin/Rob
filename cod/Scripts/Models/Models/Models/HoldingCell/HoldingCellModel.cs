using System.Runtime.CompilerServices;
using Models.Data.HoldingCell;
using Models.Models.HoldingCellDestroy;
using Models.Models.HoldingCellInitialize;
using Models.Models.HoldingCellSpawnPoint;
using Models.Models.PrimitiveModel;
using Models.References.HoldingCell;

namespace Models.Models.HoldingCell
{
	public class HoldingCellModel
	{
		[CompilerGenerated]
		private readonly int _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HoldingCellDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HoldingCellInitializeModel _003CInitialize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HoldingCellDestroyModel _003CDestroy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HoldingCellSpawnPointModel _003CSpawnPointInside_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HoldingCellSpawnPointModel _003CSpawnPointOutside_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<long> _003CLastReleaseTs_003Ek__BackingField;

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public HoldingCellDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public HoldingCellInitializeModel Initialize
		{
			[CompilerGenerated]
			get
			{
				return _003CInitialize_003Ek__BackingField;
			}
		}

		public HoldingCellDestroyModel Destroy
		{
			[CompilerGenerated]
			get
			{
				return _003CDestroy_003Ek__BackingField;
			}
		}

		public HoldingCellSpawnPointModel SpawnPointInside
		{
			[CompilerGenerated]
			get
			{
				return _003CSpawnPointInside_003Ek__BackingField;
			}
		}

		public HoldingCellSpawnPointModel SpawnPointOutside
		{
			[CompilerGenerated]
			get
			{
				return _003CSpawnPointOutside_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<long> LastReleaseTs
		{
			[CompilerGenerated]
			get
			{
				return _003CLastReleaseTs_003Ek__BackingField;
			}
		}

		public HoldingCellModel(int id, HoldingCellData data)
		{
		}
	}
}
