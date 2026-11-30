using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.MathUtils;
using Models.References.Interact;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Door
{
	[BinarySerializable]
	public class DoorDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly long _003CUnlockTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CStateChangeCooldownTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<SwingDoorPartDescription> _003CSwingParts_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<SlideDoorPartDescription> _003CSlideParts_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<DoorPartDescription> _003CParts_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyEnum<DoorBreakableColliderDescription> _003CBreakableColliders_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CUnlockCumulativePoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly OBB _003CLocalOBBForOpenedForwardState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly OBB _003CLocalOBBForOpenedBackwardState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CInteractPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractDescription _003CInteractDescription_003Ek__BackingField;

		public long UnlockTime
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlockTime_003Ek__BackingField;
			}
		}

		public long StateChangeCooldownTime
		{
			[CompilerGenerated]
			get
			{
				return _003CStateChangeCooldownTime_003Ek__BackingField;
			}
		}

		public IReadOnlyList<SwingDoorPartDescription> SwingParts
		{
			[CompilerGenerated]
			get
			{
				return _003CSwingParts_003Ek__BackingField;
			}
		}

		public IReadOnlyList<SlideDoorPartDescription> SlideParts
		{
			[CompilerGenerated]
			get
			{
				return _003CSlideParts_003Ek__BackingField;
			}
		}

		public IReadOnlyList<DoorPartDescription> Parts
		{
			[CompilerGenerated]
			get
			{
				return _003CParts_003Ek__BackingField;
			}
		}

		public ReadOnlyEnum<DoorBreakableColliderDescription> BreakableColliders
		{
			[CompilerGenerated]
			get
			{
				return _003CBreakableColliders_003Ek__BackingField;
			}
		}

		public int UnlockCumulativePoints
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlockCumulativePoints_003Ek__BackingField;
			}
		}

		public OBB LocalOBBForOpenedForwardState
		{
			[CompilerGenerated]
			get
			{
				return _003CLocalOBBForOpenedForwardState_003Ek__BackingField;
			}
		}

		public OBB LocalOBBForOpenedBackwardState
		{
			[CompilerGenerated]
			get
			{
				return _003CLocalOBBForOpenedBackwardState_003Ek__BackingField;
			}
		}

		public Vector3 InteractPoint
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractPoint_003Ek__BackingField;
			}
		}

		public InteractDescription InteractDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractDescription_003Ek__BackingField;
			}
		}

		public DoorDescription(string id, int index, long unlockTime, long stateChangeCooldownTime, IReadOnlyList<SwingDoorPartDescription> swingParts, IReadOnlyList<SlideDoorPartDescription> slideParts, ReadOnlyEnum<DoorBreakableColliderDescription> breakableColliders, int unlockCumulativePoints, OBB localOBBForOpenedForwardState, OBB localOBBForOpenedBackwardState, Vector3 interactPoint, InteractDescription interactDescription)
			: base(null, 0)
		{
		}
	}
}
