using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.References.Vehicle;

namespace Models.References.Car.CarTypes
{
	public class CarWheels : IReadOnlyList<VehicleWheelDescription>, IEnumerable<VehicleWheelDescription>, IEnumerable, IReadOnlyCollection<VehicleWheelDescription>
	{
		[CompilerGenerated]
		private readonly Vector3 _003CCenterOfMassToWheelBaseCenterOffsetInLocalSpace_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<VehicleWheelDescription> _003CValues_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CDistanceFromCenterOfMassToForwardAxle_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CDistanceFromCenterOfMassToBackwardAxle_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CEffectiveStaticModifierForForwardWheels_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CEffectiveStaticModifierForBackwardWheels_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CEffectiveStaticLoadOnForwardWheel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CEffectiveStaticLoadOnBackwardWheel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CEffectiveStaticMassOnForwardWheel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CEffectiveStaticMassOnBackwardWheel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CVerticalDistanceFromPivotToGroundInRest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CHeightFromGroundInRest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CVerticalLocalCenterFromGroundInRestRelativeToPivot_003Ek__BackingField;

		public Vector3 CenterOfMassToWheelBaseCenterOffsetInLocalSpace
		{
			[CompilerGenerated]
			get
			{
				return _003CCenterOfMassToWheelBaseCenterOffsetInLocalSpace_003Ek__BackingField;
			}
		}

		public IReadOnlyList<VehicleWheelDescription> Values
		{
			[CompilerGenerated]
			get
			{
				return _003CValues_003Ek__BackingField;
			}
		}

		public VehicleWheelDescription FlWheel
		{
			get
			{
				return null;
			}
		}

		public VehicleWheelDescription FrWheel
		{
			get
			{
				return null;
			}
		}

		public VehicleWheelDescription BlWheel
		{
			get
			{
				return null;
			}
		}

		public VehicleWheelDescription BrWheel
		{
			get
			{
				return null;
			}
		}

		public float DistanceFromCenterOfMassToForwardAxle
		{
			[CompilerGenerated]
			get
			{
				return _003CDistanceFromCenterOfMassToForwardAxle_003Ek__BackingField;
			}
		}

		public float DistanceFromCenterOfMassToBackwardAxle
		{
			[CompilerGenerated]
			get
			{
				return _003CDistanceFromCenterOfMassToBackwardAxle_003Ek__BackingField;
			}
		}

		public float EffectiveStaticModifierForForwardWheels
		{
			[CompilerGenerated]
			get
			{
				return _003CEffectiveStaticModifierForForwardWheels_003Ek__BackingField;
			}
		}

		public float EffectiveStaticModifierForBackwardWheels
		{
			[CompilerGenerated]
			get
			{
				return _003CEffectiveStaticModifierForBackwardWheels_003Ek__BackingField;
			}
		}

		public float EffectiveStaticLoadOnForwardWheel
		{
			[CompilerGenerated]
			get
			{
				return _003CEffectiveStaticLoadOnForwardWheel_003Ek__BackingField;
			}
		}

		public float EffectiveStaticLoadOnBackwardWheel
		{
			[CompilerGenerated]
			get
			{
				return _003CEffectiveStaticLoadOnBackwardWheel_003Ek__BackingField;
			}
		}

		public float EffectiveStaticMassOnForwardWheel
		{
			[CompilerGenerated]
			get
			{
				return _003CEffectiveStaticMassOnForwardWheel_003Ek__BackingField;
			}
		}

		public float EffectiveStaticMassOnBackwardWheel
		{
			[CompilerGenerated]
			get
			{
				return _003CEffectiveStaticMassOnBackwardWheel_003Ek__BackingField;
			}
		}

		public float VerticalDistanceFromPivotToGroundInRest
		{
			[CompilerGenerated]
			get
			{
				return _003CVerticalDistanceFromPivotToGroundInRest_003Ek__BackingField;
			}
		}

		public float HeightFromGroundInRest
		{
			[CompilerGenerated]
			get
			{
				return _003CHeightFromGroundInRest_003Ek__BackingField;
			}
		}

		public float VerticalLocalCenterFromGroundInRestRelativeToPivot
		{
			[CompilerGenerated]
			get
			{
				return _003CVerticalLocalCenterFromGroundInRestRelativeToPivot_003Ek__BackingField;
			}
		}

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public VehicleWheelDescription this[int index]
		{
			get
			{
				return null;
			}
		}

		public CarWheels(CarPhysics carPhysics, VehicleSuspensionDescription suspensionDescription)
		{
		}

		public IEnumerator<VehicleWheelDescription> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
