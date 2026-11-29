using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Entities.Player.BattleAssistance;

public class BattleAssistanceTargetView : MonoBehaviour, ISerializationCallbackReceiver
{
	[Header("Aim Assist")]
	[SerializeField]
	private Vector2 _aimAssistWorldRectSize;

	[Header("Auto Fire")]
	[SerializeField]
	private Vector2 _autoFireWorldRectSize;

	[field: Header("General")]
	[field: SerializeField]
	public Collider Collider { get; private set; }

	[field: SerializeField]
	public Transform CenterPoint { get; private set; }

	[field: Header("Targeting")]
	[field: SerializeField]
	public Transform MainTargetPoint { get; private set; }

	[field: SerializeField]
	public List<AdditionalTargetPoint> AdditionalTargetPoints { get; private set; }

	public Vector2 AimAssistWorldRectHalfSize
	{
		[CompilerGenerated]
		get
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

	public Vector2 AutoFireWorldRectHalfSize
	{
		[CompilerGenerated]
		get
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

	private void OnDrawGizmosSelected()
	{
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
