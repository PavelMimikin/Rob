using System.Numerics;
using Models.Models.PositionModel;
using Models.Models.RotationModel;

namespace Models.Models.TransformModel;

public interface ITransformModel : IPositionModel, IRotationModel
{
	void SetPosition(float x, float y, float z);

	void SetPosition(in Vector3 position);
}
