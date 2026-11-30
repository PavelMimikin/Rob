using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Models.PositionModel;
using Models.Models.RotationModel;

namespace Models.Models.TransformModel
{
	public interface ITransformModel : IPositionModel, IRotationModel
	{
		void SetPosition(float x, float y, float z);

		void SetPosition([In][IsReadOnly] ref Vector3 position);
	}
}
