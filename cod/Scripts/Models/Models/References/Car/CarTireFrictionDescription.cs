using System.Runtime.CompilerServices;
using Models.References.Utils;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Car
{
	[BinarySerializable]
	public class CarTireFrictionDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Curve _003CFwLongFrictionCurve_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Curve _003CFwLatFrictionCurve_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CFwFrictionStiffness_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CFwBlockFrictionStiffness_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Curve _003CBwLongFrictionCurve_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Curve _003CBwLatFrictionCurve_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CBwFrictionStiffness_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CBwBlockFrictionStiffness_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CMaxSlipRatio_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSlipRatioSlippingThreshold_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CFrictionForceApplyOffsetYAlongLinkDirection_003Ek__BackingField;

		public Curve FwLongFrictionCurve
		{
			[CompilerGenerated]
			get
			{
				return _003CFwLongFrictionCurve_003Ek__BackingField;
			}
		}

		public Curve FwLatFrictionCurve
		{
			[CompilerGenerated]
			get
			{
				return _003CFwLatFrictionCurve_003Ek__BackingField;
			}
		}

		public float FwFrictionStiffness
		{
			[CompilerGenerated]
			get
			{
				return _003CFwFrictionStiffness_003Ek__BackingField;
			}
		}

		public float FwBlockFrictionStiffness
		{
			[CompilerGenerated]
			get
			{
				return _003CFwBlockFrictionStiffness_003Ek__BackingField;
			}
		}

		public Curve BwLongFrictionCurve
		{
			[CompilerGenerated]
			get
			{
				return _003CBwLongFrictionCurve_003Ek__BackingField;
			}
		}

		public Curve BwLatFrictionCurve
		{
			[CompilerGenerated]
			get
			{
				return _003CBwLatFrictionCurve_003Ek__BackingField;
			}
		}

		public float BwFrictionStiffness
		{
			[CompilerGenerated]
			get
			{
				return _003CBwFrictionStiffness_003Ek__BackingField;
			}
		}

		public float BwBlockFrictionStiffness
		{
			[CompilerGenerated]
			get
			{
				return _003CBwBlockFrictionStiffness_003Ek__BackingField;
			}
		}

		public float MaxSlipRatio
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxSlipRatio_003Ek__BackingField;
			}
		}

		public float SlipRatioSlippingThreshold
		{
			[CompilerGenerated]
			get
			{
				return _003CSlipRatioSlippingThreshold_003Ek__BackingField;
			}
		}

		public float FrictionForceApplyOffsetYAlongLinkDirection
		{
			[CompilerGenerated]
			get
			{
				return _003CFrictionForceApplyOffsetYAlongLinkDirection_003Ek__BackingField;
			}
		}

		public CarTireFrictionDescription(string id, int index, float fwFrictionStiffness, float bwFrictionStiffness, Curve fwLongFrictionCurve, Curve bwLongFrictionCurve, Curve fwLatFrictionCurve, Curve bwLatFrictionCurve, float frictionForceApplyOffsetYAlongLinkDirection, float maxSlipRatio, float slipRatioSlippingThreshold, float fwBlockFrictionStiffness, float bwBlockFrictionStiffness)
			: base(null, 0)
		{
		}
	}
}
