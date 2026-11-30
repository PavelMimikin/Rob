using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CommandFillFlood : HistoryCommand
	{
		public byte[] floodMask;

		public int resolution;

		public Color color;

		public bool erasemode;

		[NonSerialized]
		public RenderTexture selectionMask;

		[NonSerialized]
		public Vector2 selectionMaskOffset;

		[SerializeField]
		private SelectionSnapshot selectionBeforeSnapshot;

		public byte[] selectionBeforeContentBytes;

		public CommandFillFlood()
		{
		}

		private static void ReleaseAndDestroyRecreatedMask(RenderTexture rt)
		{
		}

		public CommandFillFlood(int layerid, string channel, byte[] floodMask, int resolution, Color color, bool erasemode, Vector2 selectionMaskOffset, RenderTexture selectionMask = null, SelectionSnapshot selectionBefore = null)
		{
		}

		public override void Execute(TexturePaintData texturePaintData)
		{
		}
	}
}
