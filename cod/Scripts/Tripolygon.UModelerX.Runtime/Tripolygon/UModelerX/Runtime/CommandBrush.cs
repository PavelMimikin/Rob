using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CommandBrush : HistoryCommand
	{
		public Vector3[] position;

		public float[] brushsize;

		public Color[] colors;

		public Vector3 cameraposition;

		public Vector3 cameradirection;

		public Vector3 cameraup;

		public BrushShape brushshape;

		public float hardness;

		public bool frontonly;

		public bool iso;

		[SerializeField]
		protected SelectionSnapshot selectionBeforeSnapshot;

		public CommandBrush()
		{
		}

		public CommandBrush(string channel, int layerid, Vector3 cameraposition, Vector3 cameradirection, Vector3[] position, Vector3 cameraup, float[] brushsize, BrushShape brushshape, float hardness, Color[] colors, bool frontonly, bool iso, SelectionSnapshot selectionBefore = null)
		{
		}
	}
}
