using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CommandFillPolygon : HistoryCommand
	{
		public byte[] polygonlist;

		public bool erasemode;

		public bool meshmode;

		public Color color;

		[NonSerialized]
		public RenderTexture selectionMask;

		[NonSerialized]
		public Vector2 selectionMaskOffset;

		[SerializeField]
		private SelectionSnapshot selectionBeforeSnapshot;

		public byte[] selectionBeforeContentBytes;

		public CommandFillPolygon()
		{
		}

		private static void ReleaseAndDestroyRecreatedMask(RenderTexture rt)
		{
		}

		public CommandFillPolygon(int layerid, string channel, byte[] polygonlist, Color color, bool erasemode, bool meshmode, Vector2 selectionMaskOffset, RenderTexture selectionMask = null, SelectionSnapshot selectionBefore = null)
		{
		}

		public override void Execute(TexturePaintData texturePaintData)
		{
		}
	}
}
