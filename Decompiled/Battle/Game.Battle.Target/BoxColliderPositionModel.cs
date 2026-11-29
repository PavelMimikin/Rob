using Models.Models.PositionModel;
using UnityEngine;

namespace Game.Battle.Target;

public class BoxColliderPositionModel : IPositionModel
{
	private readonly BoxCollider _interactCenterCollider;

	public float X => 0f;

	public float Y => 0f;

	public float Z => 0f;

	public BoxColliderPositionModel(BoxCollider interactCenterCollider)
	{
	}
}
