using Models.Data.SettingsOverride.Cars;
using Models.References.Utils;

namespace Models.Models.CarTireFrictionSettingsOverride;

public class CarTireFrictionSettingsOverrideModel
{
	private readonly CarTireFrictionSettingsOverrideData _data;

	private int _dataVersion;

	private Curve _fwLongFrictionCurve;

	private Curve _fwLatFrictionCurve;

	private Curve _bwLongFrictionCurve;

	private Curve _bwLatFrictionCurve;

	public bool OverrideEnabled => false;

	public Curve FWLongFrictionCurve => null;

	public Curve FWLatFrictionCurve => null;

	public float FWFrictionStiffness => 0f;

	public float FWBlockFrictionStiffness => 0f;

	public Curve BWLongFrictionCurve => null;

	public Curve BWLatFrictionCurve => null;

	public float BWFrictionStiffness => 0f;

	public float BWBlockFrictionStiffness => 0f;

	public float FrictionForceApplyOffsetYAlongLinkDirection => 0f;

	public CarTireFrictionSettingsOverrideModel(CarTireFrictionSettingsOverrideData data)
	{
	}

	public void SetOverrideData(byte[] fwLongFrictionCurve, byte[] fwLatFrictionCurve, float fwFrictionStiffness, float fwBlockFrictionStiffness, byte[] bwLongFrictionCurve, byte[] bwLatFrictionCurve, float bwFrictionStiffness, float bwBlockFrictionStiffness, float frictionForceApplyOffsetYAlongLinkDirection)
	{
	}

	private void AlignLocalVersionWithDataVersion()
	{
	}
}
