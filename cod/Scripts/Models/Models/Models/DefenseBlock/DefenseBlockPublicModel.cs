using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.Models.DefenseBlockPublicDestroy;
using Models.Models.DefenseBlockPublicInitialize;
using Models.Models.DescriptionModel;
using Models.Models.PrimitiveModel;
using Models.References.DefenseBlock;

namespace Models.Models.DefenseBlock
{
	public class DefenseBlockPublicModel
	{
		[CompilerGenerated]
		private readonly DescriptionModel<LocationDefenseBlockDescription> _003CDescriptionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<long> _003CRaidLockTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsRaided_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsSlotsEmpty_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DefenseBlockPublicInitializeModel _003CInitializeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DefenseBlockPublicDestroyModel _003CDestroyModel_003Ek__BackingField;

		public bool IsPartiallyRaided
		{
			get
			{
				return false;
			}
		}

		public DescriptionModel<LocationDefenseBlockDescription> DescriptionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDescriptionModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<long> RaidLockTs
		{
			[CompilerGenerated]
			get
			{
				return _003CRaidLockTs_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> IsRaided
		{
			[CompilerGenerated]
			get
			{
				return _003CIsRaided_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> IsSlotsEmpty
		{
			[CompilerGenerated]
			get
			{
				return _003CIsSlotsEmpty_003Ek__BackingField;
			}
		}

		public DefenseBlockPublicInitializeModel InitializeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInitializeModel_003Ek__BackingField;
			}
		}

		public DefenseBlockPublicDestroyModel DestroyModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDestroyModel_003Ek__BackingField;
			}
		}

		public DefenseBlockPublicModel(TimestampData raidLockTs, BoolData isRaided, BoolData isSlotsEmpty)
		{
		}

		public void Repair()
		{
		}
	}
}
