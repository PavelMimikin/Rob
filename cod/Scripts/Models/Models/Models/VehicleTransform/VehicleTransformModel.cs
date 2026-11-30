using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Replication.Data.Primitive;
using Models.Models.PositionModel;

namespace Models.Models.VehicleTransform
{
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

		public float X
		{
			get
			{
				return 0f;
			}
		}

		public float Y
		{
			get
			{
				return 0f;
			}
		}

		public float Z
		{
			get
			{
				return 0f;
			}
		}

		public Vector3 PivotWorldPosition
		{
			get
			{
				return default(Vector3);
			}
		}

		public Quaternion PivotWorldOrientation
		{
			get
			{
				return default(Quaternion);
			}
		}

		public Vector4 PivotWorldOrientationAsVector4
		{
			get
			{
				return default(Vector4);
			}
		}

		public Vector3 CenterOfMassPosition
		{
			get
			{
				return default(Vector3);
			}
		}

		public Quaternion CenterOfMassOrientation
		{
			get
			{
				return default(Quaternion);
			}
		}

		public Vector4 CenterOfMassOrientationAsVector4
		{
			get
			{
				return default(Vector4);
			}
		}

		public VehicleTransformModel(IPrimitiveData<Vector3> position, IPrimitiveData<Vector4> orientation, [In][IsReadOnly] ref Vector3 centerOfMassToPivotOffsetInLocalSpace, [In][IsReadOnly] ref Vector3 pivotToCenterOfMassOffsetInLocalSpace)
		{
		}

		public void SetPivotWorldTransform([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation)
		{
		}

		public void SetPivotWorldPosition([In][IsReadOnly] ref Vector3 position)
		{
		}

		public void SetPivotWorldOrientation([In][IsReadOnly] ref Quaternion orientation)
		{
		}

		public void SetCenterOfMassWorldTransform([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation)
		{
		}

		public void SetCenterOfMassWorldPosition([In][IsReadOnly] ref Vector3 position)
		{
		}

		public void SetCenterOfMassWorldOrientation([In][IsReadOnly] ref Quaternion orientation)
		{
		}

		public Vector3 CalculatePivotForCenterOfMass([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation)
		{
			return default(Vector3);
		}

		public Vector3 CalculateCenterOfMassForPivot([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation)
		{
			return default(Vector3);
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
}
