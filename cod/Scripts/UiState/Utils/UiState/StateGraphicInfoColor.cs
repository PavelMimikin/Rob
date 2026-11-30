using System;
using ColorTheme;
using UnityEngine;

namespace Utils.UiState
{
	[Serializable]
	public class StateGraphicInfoColor : StateInfo<GraphicsPalette>
	{
		[SerializeField]
		public PaletteColor _paletteColor;

		public override void Apply(GraphicsPalette target)
		{
		}

		public override void Take(GraphicsPalette target)
		{
		}
	}
}
