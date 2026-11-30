using Game.Battle.Entities.DefenseBlock;
using Game.Battle.Target;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Entities.Plot.Builder
{
	public class PlotDefenseBlockView : MonoBehaviour, IDefenseBlockView
	{
		[SerializeField]
		private Vector3 _markerPosition;

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; set; }

		[field: SerializeField]
		[field: EnumInfo(typeof(DefenseBlockState))]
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
