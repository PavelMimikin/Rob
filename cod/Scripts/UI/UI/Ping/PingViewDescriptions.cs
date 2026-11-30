using ColorTheme;
using UnityEngine;

namespace UI.Ping
{
	public class PingViewDescriptions : ScriptableObject
	{
		[SerializeField]
		private int _lowPing;

		[SerializeField]
		private int _mediumPing;

		[SerializeField]
		private PaletteColor _lowPingPaletteColor;

		[SerializeField]
		private PaletteColor _mediumPingPaletteColor;

		[SerializeField]
		private PaletteColor _highPingPaletteColor;

		public Color GetProperColor(int ping)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Color);
		}
	}
}
