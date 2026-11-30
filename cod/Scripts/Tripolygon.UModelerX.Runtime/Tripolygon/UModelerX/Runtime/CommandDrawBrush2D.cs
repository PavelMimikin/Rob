using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CommandDrawBrush2D : HistoryCommand, ISerializationCallbackReceiver
	{
		public Vector3[] position;

		public float[] brushsize;

		public BrushShape brushshape;

		public float hardness;

		public Color[] colors;

		public float size;

		public bool oldBrush;

		[NonSerialized]
		public List<Vector3> runtimePositions;

		[NonSerialized]
		public List<float> runtimeSizes;

		[NonSerialized]
		public List<Color> runtimeColors;

		[SerializeField]
		public SelectionSnapshot selectionBeforeSnapshot;

		public CommandDrawBrush2D()
		{
		}

		public CommandDrawBrush2D(int layerid, string channel, Vector3[] brushpositions, float brushsize, BrushShape brushshape, float hardness, Color color, SelectionSnapshot selectionBefore = null)
		{
		}

		public CommandDrawBrush2D(int layerid, string channel, Vector3[] brushpositions, float[] brushsizes, Color[] colors, BrushShape brushshape, float hardness, SelectionSnapshot selectionBefore = null)
		{
		}

		public void OnAfterDeserialize()
		{
		}

		public void OnBeforeSerialize()
		{
		}

		protected RenderTexture GetSelectionMask(TexturePaintData data)
		{
			return null;
		}

		public override void Execute(TexturePaintData texturePaintData)
		{
		}

		public override void ExecuteForPreview(TexturePaintData texturePaintData, RenderTexture target)
		{
		}

		private void ApplySelectionMask(RenderTexture brushResult, RenderTexture original, RenderTexture mask)
		{
		}

		private void DrawBrush2D(TexturePaintData texturePaintData, RenderTexture target, RenderTexture source)
		{
		}
	}
}
