using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using References.Attributes;

namespace Models.References.Vehicle.Seat
{
	[BinarySerializable]
	public class VehicleSeatDescription
	{
		[CompilerGenerated]
		private readonly int _003CType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CLocalPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CLocalExitPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsDriver_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanChangeRadio_003Ek__BackingField;

		public int Type
		{
			[CompilerGenerated]
			get
			{
				return _003CType_003Ek__BackingField;
			}
		}

		public Vector3 LocalPosition
		{
			[CompilerGenerated]
			get
			{
				return _003CLocalPosition_003Ek__BackingField;
			}
		}

		public Vector3 LocalExitPosition
		{
			[CompilerGenerated]
			get
			{
				return _003CLocalExitPosition_003Ek__BackingField;
			}
		}

		public bool IsDriver
		{
			[CompilerGenerated]
			get
			{
				return _003CIsDriver_003Ek__BackingField;
			}
		}

		public bool CanChangeRadio
		{
			[CompilerGenerated]
			get
			{
				return _003CCanChangeRadio_003Ek__BackingField;
			}
		}

		public VehicleSeatDescription(int type, [In][IsReadOnly] ref Vector3 localPosition, [In][IsReadOnly] ref Vector3 localExitPosition)
		{
		}

		private bool IsFlagSet(int flag)
		{
			return false;
		}
	}
}
