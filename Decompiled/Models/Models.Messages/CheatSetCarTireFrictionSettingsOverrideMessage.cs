using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Car;

namespace Models.Messages;

public class CheatSetCarTireFrictionSettingsOverrideMessage : Message
{
	private readonly IPrimitiveData<CarDescription> _car;

	private readonly IPrimitiveData<byte[]> _fwLongFrictionCurve;

	private readonly IPrimitiveData<byte[]> _fwLatFrictionCurve;

	private readonly IPrimitiveData<float> _fwFrictionStiffness;

	private readonly IPrimitiveData<float> _fwBlockFrictionStiffness;

	private readonly IPrimitiveData<byte[]> _bwLongFrictionCurve;

	private readonly IPrimitiveData<byte[]> _bwLatFrictionCurve;

	private readonly IPrimitiveData<float> _bwFrictionStiffness;

	private readonly IPrimitiveData<float> _bwBlockFrictionStiffness;

	private readonly IPrimitiveData<float> _frictionForceApplyOffsetYAlongLinkDirection;

	public override string Type => null;

	public CarDescription Car => null;

	public byte[] FWLongFrictionCurve => null;

	public byte[] FWLatFrictionCurve => null;

	public float FWFrictionStiffness => 0f;

	public float FWBlockFrictionStiffness => 0f;

	public byte[] BWLongFrictionCurve => null;

	public byte[] BWLatFrictionCurve => null;

	public float BWFrictionStiffness => 0f;

	public float BWBlockFrictionStiffness => 0f;

	public float FrictionForceApplyOffsetYAlongLinkDirection => 0f;

	public CheatSetCarTireFrictionSettingsOverrideMessage(CarDescription car, byte[] fwLongFrictionCurve, byte[] fwLatFrictionCurve, float fwFrictionStiffness, float fwBlockFrictionStiffness, byte[] bwLongFrictionCurve, byte[] bwLatFrictionCurve, float bwFrictionStiffness, float bwBlockFrictionStiffness, float frictionForceApplyOffsetYAlongLinkDirection)
	{
	}

	public CheatSetCarTireFrictionSettingsOverrideMessage()
	{
	}
}
