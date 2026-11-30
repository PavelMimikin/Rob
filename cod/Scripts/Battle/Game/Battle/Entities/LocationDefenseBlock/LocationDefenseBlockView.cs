using Game.Battle.Entities.DefenseBlock;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Entities.LocationDefenseBlock
{
	public class LocationDefenseBlockView : MonoBehaviour, IDefenseBlockView
	{
		[SerializeField]
		private Transform _marker;

		[field: SerializeField]
		public EnumStateElement<DefenseBlockState> Status { get; private set; }

		public Vector3 MarkerPosition
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
		}

		public Transform ViewTransform
		{
			get
			{
				return null;
			}
		}
	}
}
