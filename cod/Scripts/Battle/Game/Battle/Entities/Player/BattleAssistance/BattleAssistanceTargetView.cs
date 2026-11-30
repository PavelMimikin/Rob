using System.Collections.Generic;
using UnityEngine;

namespace Game.Battle.Entities.Player.BattleAssistance
{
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

		public Vector2 AimAssistWorldRectHalfSize { get; private set; }

		public Vector2 AutoFireWorldRectHalfSize { get; private set; }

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
}
