using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Models.PositionModel;
using Models.Models.RotationModel;

namespace Models.Models.TransformModel
{
	public class CharacterTransformModel : ITransformModel, IPositionModel, IRotationModel
	{
		public float X { get; private set; }

		public float Y { get; private set; }

		public float Z { get; private set; }

		public float Rx
		{
			get
			{
				return 0f;
			}
		}

		public float Ry
		{
			get
			{
				return 0f;
			}
		}

		public float Rz
		{
			get
			{
				return 0f;
			}
		}

		public float Pitch { get; set; }

		public float Yaw { get; set; }

		public float Roll { get; set; }

		public void SetPosition(float x, float y, float z)
		{
		}

		public void SetPosition([In][IsReadOnly] ref Vector3 position)
		{
		}

		public override string ToString()
		{
			return null;
		}

		void ITransformModel.SetPosition([In][IsReadOnly] ref Vector3 position)
		{
		}
	}
}
