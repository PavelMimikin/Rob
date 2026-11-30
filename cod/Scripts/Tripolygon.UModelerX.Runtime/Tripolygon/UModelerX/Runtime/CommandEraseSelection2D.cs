using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CommandEraseSelection2D : HistoryCommand
	{
		public byte[] beforeTextureBytes;

		public byte[] afterTextureBytes;

		public int textureResolution;

		[SerializeField]
		private SelectionSnapshot selectionBeforeSnapshot;

		public CommandEraseSelection2D()
		{
		}

		public CommandEraseSelection2D(int layerid, string channel, byte[] beforeTextureBytes, byte[] afterTextureBytes, int resolution, SelectionSnapshot selectionBefore = null)
		{
		}

		public override void Execute(TexturePaintData texturePaintData)
		{
		}
	}
}
