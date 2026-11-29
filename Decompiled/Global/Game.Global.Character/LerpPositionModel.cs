using Models.Models.PositionModel;
using UnityEngine;

namespace Game.Global.Character;

public class LerpPositionModel : IPositionModel
{
	private Vector3 _pos;

	private const float MoveSpeed = 3f;

	private const float MaxSpeed = 50f;

	public float X => 0f;

	public float Y => 0f;

	public float Z => 0f;

	public void SetPositionLerp(Vector3 newPos)
	{
	}

	public void SetPosition(Vector3 pos)
	{
	}
}
