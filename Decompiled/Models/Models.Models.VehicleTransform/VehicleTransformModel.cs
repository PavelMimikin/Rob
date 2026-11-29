using System.Numerics;
using Framework.Replication.Data.Primitive;
using Models.Models.PositionModel;

namespace Models.Models.VehicleTransform;

public class VehicleTransformModel : IPositionModel
{
	private readonly IPrimitiveData<Vector3> _position;

	private readonly IPrimitiveData<Vector4> _orientation;

	private readonly Vector3 _centerOfMassToPivotOffsetInLocalSpace;

	private readonly Vector3 _pivotToCenterOfMassOffsetInLocalSpace;

	private Vector3 _centerOfMassPosition;

	private Quaternion _centerOfMassOrientation;

	private Vector3 _centerOfMassPivotBasedPosition;

	private Vector4 _centerOfMassPivotBasedOrientationAsVector4;

	public float X => 0f;

	public float Y => 0f;

	public float Z => 0f;

	public Vector3 PivotWorldPosition => default;

	public Quaternion PivotWorldOrientation => default;

	public Vector4 PivotWorldOrientationAsVector4 => default;

	public Vector3 CenterOfMassPosition => default;

	public Quaternion CenterOfMassOrientation => default;

	public Vector4 CenterOfMassOrientationAsVector4 => default;

	public VehicleTransformModel(IPrimitiveData<Vector3> position, IPrimitiveData<Vector4> orientation, in Vector3 centerOfMassToPivotOffsetInLocalSpace, in Vector3 pivotToCenterOfMassOffsetInLocalSpace)
	{
	}

	public void SetPivotWorldTransform(in Vector3 position, in Quaternion orientation)
	{
	}

	public void SetPivotWorldPosition(in Vector3 position)
	{
	}

	public void SetPivotWorldOrientation(in Quaternion orientation)
	{
	}

	public void SetCenterOfMassWorldTransform(in Vector3 position, in Quaternion orientation)
	{
	}

	public void SetCenterOfMassWorldPosition(in Vector3 position)
	{
	}

	public void SetCenterOfMassWorldOrientation(in Quaternion orientation)
	{
	}

	public Vector3 CalculatePivotForCenterOfMass(in Vector3 position, in Quaternion orientation)
	{
		return default;
	}

	public Vector3 CalculateCenterOfMassForPivot(in Vector3 position, in Quaternion orientation)
	{
		return default;
	}

	private bool IsNeedUpdateCenterOfMass()
	{
		return false;
	}

	private void RecalculateCenterOfMass()
	{
	}

	private void TryRecalculateCenterOfMass()
	{
	}

	private void RecalculatePivot()
	{
	}
}
