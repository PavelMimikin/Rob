using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Entities.Player.Models;

public struct PopupData
{
	public bool IsRight { get; set; }

	public bool IsBadPrediction { get; private set; }

	public bool IsHead { get; private set; }

	public bool IsArmor { get; private set; }

	public bool IsImmune { get; private set; }

	public float AnimRndX { get; set; }

	public float AnimRndY { get; set; }

	public Vector3 Position
	{
		[CompilerGenerated]
		readonly get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public long RemoveTime { get; set; }

	public int Damage { get; private set; }

	public void SetDamageData(bool isRight, bool isBadPrediction, bool isHead, bool isArmor, bool isImmune, Vector3 position, int damage)
	{
	}
}
