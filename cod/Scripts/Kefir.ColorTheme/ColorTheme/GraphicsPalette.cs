using UnityEngine;
using UnityEngine.UI;

namespace ColorTheme
{
	[ExecuteAlways]
	[RequireComponent(typeof(Graphic))]
	[HelpURL("https://confluence.i.kefir.games/pages/viewpage.action?pageId=156140887")]
	public class GraphicsPalette : MonoBehaviour
	{
		public static bool IsMigrating;

		[field: SerializeField]
		public Graphic Target { get; private set; }

		[field: SerializeField]
		public PaletteColor PaletteColor { get; private set; }

		public void SetColor(PaletteColor color)
		{
		}

		private void Awake()
		{
		}

		private void TryUpdateColor()
		{
		}
	}
}
