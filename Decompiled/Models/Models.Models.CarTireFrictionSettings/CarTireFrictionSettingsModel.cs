using Models.Models.CarTireFrictionSettingsOverride;
using Models.References.Car;
using Models.References.Utils;

namespace Models.Models.CarTireFrictionSettings;

public class CarTireFrictionSettingsModel
{
	private readonly CarTireFrictionDescription _tireFrictionDescription;

	private readonly CarTireFrictionSettingsOverrideModel _overrideModel;

	public Curve FWLongFrictionCurve => null;

	public Curve FWLatFrictionCurve => null;

	public float FWFrictionStiffness => 0f;

	public float FWBlockFrictionStiffness => 0f;

	public Curve BWLongFrictionCurve => null;

	public Curve BWLatFrictionCurve => null;

	public float BWFrictionStiffness => 0f;

	public float BWBlockFrictionStiffness => 0f;

	public float MaxSlipRatio => 0f;

	public float SlipRatioSlippingThreshold => 0f;

	public float FrictionForceApplyOffsetYAlongLinkDirection => 0f;

	public CarTireFrictionSettingsModel(CarTireFrictionDescription tireFrictionDescription, CarTireFrictionSettingsOverrideModel overrideModel)
	{
	}
}
