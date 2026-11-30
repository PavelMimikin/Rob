using ColorTheme;
using Game.Battle.NetStats.PacketStats;
using TMPro;
using UnityEngine;

namespace Game.Battle.NetStats.StatsGraph
{
	public class PacketStatsGraphView : StatsGraphView<FramePacketsModel>, ISerializationCallbackReceiver
	{
		[SerializeField]
		public TextMeshProUGUI MaxValue;

		[SerializeField]
		private PaletteColor _separatorColor;

		[SerializeField]
		private PaletteColor _updateDiffColor;

		[SerializeField]
		private PaletteColor _updateWholeColor;

		[SerializeField]
		private PaletteColor _initColor;

		[SerializeField]
		private PaletteColor _notificationColor;

		[SerializeField]
		private PaletteColor _debugColor;

		[SerializeField]
		private PaletteColor _otherwiseColor;

		[SerializeField]
		public int AmountBytesPerPixel;

		[SerializeField]
		private int _separatorBlockSize;

		[SerializeField]
		private int _minimumBlockSize;

		[SerializeField]
		private PaletteColor _mtuLineColor;

		private Color[] _horizontalMTULine;

		private Color _mtuLine;

		private Color32 _separator;

		private Color32 _updateDiff;

		private Color32 _updateWhole;

		private Color32 _init;

		private Color32 _notification;

		private Color32 _debug;

		private Color32 _anticheat;

		private Color32 _otherwise;

		protected override void FillColumn(FramePacketsModel data, Color32[] textureData, int width, int height, int x)
		{
		}

		protected override void PostProcessing(Texture2D texture2D, int width)
		{
		}

		private void FillBlock(ref int y, int size, Color32 color, Color32[] textureData, int height, int width, int x)
		{
		}

		private Color32 PacketNameToColor(NetworkStatsPacketType networkStatsPacketType)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Color32);
		}

		public override void OnAfterDeserialize()
		{
		}
	}
}
