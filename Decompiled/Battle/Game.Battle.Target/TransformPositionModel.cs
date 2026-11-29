using Models.Models.PositionModel;
using UnityEngine;

namespace Game.Battle.Target;

public class TransformPositionModel : IPositionModel
{
	private readonly Transform _transform;

	public float X => 0f;

	public float Y => 0f;

	public float Z => 0f;

	public TransformPositionModel(Transform transform)
	{
	}
}
