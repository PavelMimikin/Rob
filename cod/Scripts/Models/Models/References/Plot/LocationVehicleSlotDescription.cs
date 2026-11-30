using System.Numerics;
using System.Runtime.CompilerServices;

namespace Models.References.Plot
{
	public class LocationVehicleSlotDescription<T>
	{
		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly T _003CSlotDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Quaternion _003COrientation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CInitialDirtyLevel_003Ek__BackingField;

		public int EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
			}
		}

		public T SlotDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CSlotDescription_003Ek__BackingField;
			}
		}

		public Vector3 Position
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition_003Ek__BackingField;
			}
		}

		public Quaternion Orientation
		{
			[CompilerGenerated]
			get
			{
				return _003COrientation_003Ek__BackingField;
			}
		}

		public float InitialDirtyLevel
		{
			[CompilerGenerated]
			get
			{
				return _003CInitialDirtyLevel_003Ek__BackingField;
			}
		}

		public LocationVehicleSlotDescription(int entityId, T slotDescription, Vector3 position, Quaternion orientation, float initialDirtyLevel)
		{
		}
	}
}
