using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CommandMoveSelection : SelectionHistoryCommand
	{
		public Vector2 offsetUV;

		public Vector2[] newQuadCorners;

		public CommandMoveSelection()
		{
		}

		public CommandMoveSelection(int layerid, string channel, SelectionSnapshot beforeState)
		{
		}

		public override void Execute(TexturePaintData texturePaintData)
		{
		}

		private void RefreshLayerAfterExecute(TexturePaintData texturePaintData)
		{
		}

		public override void ExecuteForPreview(TexturePaintData texturePaintData, RenderTexture target)
		{
		}
	}
}
