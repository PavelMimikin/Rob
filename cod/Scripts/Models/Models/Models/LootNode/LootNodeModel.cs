using System.Runtime.CompilerServices;
using Models.Data;
using Models.Models.LootNodeReset;
using Models.Models.LootNodeSteps;
using Models.Models.PrimitiveModel;
using Models.References.Container;
using Models.References.LootNode;

namespace Models.Models.LootNode
{
	public class LootNodeModel
	{
		[CompilerGenerated]
		private readonly LocationLootNodeDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LootNodeStepsModel _003CStepsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<UnlockStateDescription> _003CUnlockState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LootNodeResetModel _003CResetModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsEmptyModel_003Ek__BackingField;

		public LocationLootNodeDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public LootNodeStepsModel StepsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CStepsModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<UnlockStateDescription> UnlockState
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlockState_003Ek__BackingField;
			}
		}

		public LootNodeResetModel ResetModel
		{
			[CompilerGenerated]
			get
			{
				return _003CResetModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> IsEmptyModel
		{
			[CompilerGenerated]
			get
			{
				return _003CIsEmptyModel_003Ek__BackingField;
			}
		}

		public LootNodeModel(LootNodeData data, LocationLootNodeDescription description)
		{
		}
	}
}
