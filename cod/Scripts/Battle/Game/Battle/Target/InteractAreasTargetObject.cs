using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Targets;
using Models.MathUtils;
using Models.Models.PositionModel;
using Models.Models.RotationModel;

namespace Game.Battle.Target
{
	public class InteractAreasTargetObject : ITargetObject
	{
		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetHintObject _003CTargetHintObject_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<OBB> _003CAreas_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CAreasAreLocalSpace_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractAreasTargetSubsystem.Options _003COptions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPositionModel _003CPositionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IRotationModel _003CRotationModel_003Ek__BackingField;

		public int EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
			}
		}

		public TargetName TargetName { get; set; }

		public TargetHintObject TargetHintObject
		{
			[CompilerGenerated]
			get
			{
				return _003CTargetHintObject_003Ek__BackingField;
			}
		}

		public IReadOnlyList<OBB> Areas
		{
			[CompilerGenerated]
			get
			{
				return _003CAreas_003Ek__BackingField;
			}
		}

		public bool AreasAreLocalSpace
		{
			[CompilerGenerated]
			get
			{
				return _003CAreasAreLocalSpace_003Ek__BackingField;
			}
		}

		public InteractAreasTargetSubsystem.Options Options
		{
			[CompilerGenerated]
			get
			{
				return _003COptions_003Ek__BackingField;
			}
		}

		public IPositionModel PositionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPositionModel_003Ek__BackingField;
			}
		}

		public IRotationModel RotationModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRotationModel_003Ek__BackingField;
			}
		}

		public InteractAreasTargetObject(int entityId, IReadOnlyList<OBB> areas, TargetName targetName, InteractAreasTargetSubsystem.Options options, IPositionModel positionModel, TargetHintObject targetHintObject)
		{
		}

		public InteractAreasTargetObject(int entityId, IReadOnlyList<OBB> areas, TargetName targetName, InteractAreasTargetSubsystem.Options options, IPositionModel positionModel, IRotationModel rotationModel, TargetHintObject targetHintObject)
		{
		}
	}
}
