using Game.Battle.NetStats.ConnectionStats;
using UnityEngine;

namespace Game.Battle.NetStats.StatsGraph
{
	public class ConnectionStatsGraphView : StatsGraphView<ConnectionState>
	{
		[SerializeField]
		private Color32 _disconnectedColor;

		[SerializeField]
		private Color32 _connectingColor;

		[SerializeField]
		private Color32 _authorizingColor;

		[SerializeField]
		private Color32 _connectedColor;

		protected override void FillColumn(ConnectionState data, Color32[] textureData, int width, int height, int x)
		{
		}

		private Color32 GetColorByState(ConnectionState state)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Color32);
		}
	}
}
