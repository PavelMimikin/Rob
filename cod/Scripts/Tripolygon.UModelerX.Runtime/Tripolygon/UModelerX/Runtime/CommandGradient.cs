using System;
using Tripolygon.UModeler.UI.Data;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CommandGradient : HistoryCommand
	{
		public Vector2 startUV;

		public Vector2 endUV;

		public Gradient gradient;

		[NonSerialized]
		private RenderTexture selectionMask;

		[NonSerialized]
		private Vector2 selectionMaskOffset;

		[NonSerialized]
		private bool _preparedMaskFromContext;

		[SerializeField]
		private SelectionSnapshot selectionBeforeSnapshot;

		public byte[] selectionBeforeContentBytes;

		public CommandGradient()
		{
		}

		public CommandGradient(int layerid, string channel, Vector2 startUV, Vector2 endUV, Gradient gradient, Vector2 selectionMaskOffset, RenderTexture selectionMask = null, SelectionSnapshot selectionBefore = null)
		{
		}

		private ValueTuple<RenderTexture, Vector2, bool> GetEffectiveSelectionMask(TexturePaintData data)
		{
			return default(ValueTuple<RenderTexture, Vector2, bool>);
		}

		public override void Execute(TexturePaintData texturePaintData)
		{
		}

		public override void ExecuteForPreview(TexturePaintData data, RenderTexture target)
		{
		}

		private void DrawGradient(RenderTexture source, RenderTexture maintex)
		{
		}

		private void ApplySelectionMask(RenderTexture source, RenderTexture target, RenderTexture mask, Vector2 maskOffset)
		{
		}
	}
}
