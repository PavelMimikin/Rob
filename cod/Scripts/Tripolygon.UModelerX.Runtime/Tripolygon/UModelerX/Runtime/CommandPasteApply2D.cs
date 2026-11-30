using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CommandPasteApply2D : HistoryCommand
	{
		public Vector2 offsetUV;

		public byte[] baseTextureBytes;

		public byte[] selectionContentBytes;

		public int textureResolution;

		public int selectionMaskResolution;

		public byte[] selectionMaskPixels;

		public CommandPasteApply2D()
		{
		}

		public CommandPasteApply2D(int layerid, string channel, Vector2 offsetUV, byte[] baseTextureBytes, byte[] selectionContentBytes, int textureResolution, int selectionMaskResolution, byte[] selectionMaskPixels)
		{
		}

		public override void Execute(TexturePaintData texturePaintData)
		{
		}
	}
}
