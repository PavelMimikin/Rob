using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.MathUtils;
using Models.Models.PositionModel;
using Models.Models.RotationModel;

namespace Game.Battle.Target
{
	[IsReadOnly]
	public struct InteractAreaDebugEntry
	{
		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<OBB> _003CAreas_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractAreaHitResult _003CResult_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CAreAreasInLocalSpace_003Ek__BackingField;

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

		public IReadOnlyList<OBB> Areas
		{
			[CompilerGenerated]
			get
			{
				return _003CAreas_003Ek__BackingField;
			}
		}

		public InteractAreaHitResult Result
		{
			[CompilerGenerated]
			get
			{
				return _003CResult_003Ek__BackingField;
			}
		}

		public bool AreAreasInLocalSpace
		{
			[CompilerGenerated]
			get
			{
				return _003CAreAreasInLocalSpace_003Ek__BackingField;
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

		public InteractAreaDebugEntry(int entityId, IReadOnlyList<OBB> areas, InteractAreaHitResult result, bool areAreasInLocalSpace, IPositionModel positionModel, IRotationModel rotationModel)
		{
			_003CEntityId_003Ek__BackingField = 0;
			_003CAreas_003Ek__BackingField = null;
			_003CResult_003Ek__BackingField = default(InteractAreaHitResult);
			_003CAreAreasInLocalSpace_003Ek__BackingField = false;
			_003CPositionModel_003Ek__BackingField = null;
			_003CRotationModel_003Ek__BackingField = null;
		}
	}
}
