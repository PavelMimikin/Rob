using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Models.References.Vehicle
{
	public class VehicleWheelDescription
	{
		[CompilerGenerated]
		private readonly bool _003CIsForward_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsLeft_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CLinkLocalOffsetFromCenterOfMass_003Ek__BackingField;

		public bool IsForward
		{
			[CompilerGenerated]
			get
			{
				return _003CIsForward_003Ek__BackingField;
			}
		}

		public bool IsLeft
		{
			[CompilerGenerated]
			get
			{
				return _003CIsLeft_003Ek__BackingField;
			}
		}

		public Vector3 LinkLocalOffsetFromCenterOfMass
		{
			[CompilerGenerated]
			get
			{
				return _003CLinkLocalOffsetFromCenterOfMass_003Ek__BackingField;
			}
		}

		public VehicleWheelDescription(bool isForward, bool isLeft, Vector3 linkLocalOffsetFromCenterOfMass)
		{
		}

		public static IReadOnlyList<VehicleWheelDescription> CalculateWheelsFromWheelBase([In][IsReadOnly] ref Vector3 centerOfMassToWheelBaseCenterOffsetInLocalSpace, float wheelBaseWidth, float wheelBaseLength)
		{
			return null;
		}
	}
}
