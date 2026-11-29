using Models.References.Utils;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Car;

[BinarySerializable]
public class CarTireFrictionDescription : MyEnumItem
{
	public Curve FwLongFrictionCurve { get; }

	public Curve FwLatFrictionCurve { get; }

	public float FwFrictionStiffness { get; }

	public float FwBlockFrictionStiffness { get; }

	public Curve BwLongFrictionCurve { get; }

	public Curve BwLatFrictionCurve { get; }

	public float BwFrictionStiffness { get; }

	public float BwBlockFrictionStiffness { get; }

	public float MaxSlipRatio { get; }

	public float SlipRatioSlippingThreshold { get; }

	public float FrictionForceApplyOffsetYAlongLinkDirection { get; }

	public CarTireFrictionDescription(string id, int index, float fwFrictionStiffness, float bwFrictionStiffness, Curve fwLongFrictionCurve, Curve bwLongFrictionCurve, Curve fwLatFrictionCurve, Curve bwLatFrictionCurve, float frictionForceApplyOffsetYAlongLinkDirection, float maxSlipRatio, float slipRatioSlippingThreshold, float fwBlockFrictionStiffness, float bwBlockFrictionStiffness)
		: base(null, 0)
	{
	}
}
