using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CommandDrawSticker : HistoryCommand
	{
		public Vector3 cameraposition;

		public Vector3 cameradirection;

		public Texture texture;

		public bool frontonly;

		public bool iso;

		public List<Vector3> positions;

		public List<float> rotations;

		public List<Vector3> normals;

		public List<Vector3> decalsizes;

		public List<Color> colors;

		public CommandDrawSticker()
		{
		}

		public CommandDrawSticker(string channel, int layerid, Vector3 cameraposition, Vector3 cameradirection, Vector3 position, float rotation, Vector3 normal, Vector3 decalsize, Texture texture, Color color, bool frontonly)
		{
		}

		public override void Execute(TexturePaintData texturePaintData)
		{
		}

		public override void ExecuteForPreview(TexturePaintData texturePaintData, RenderTexture target)
		{
		}

		public bool Combine(Vector3 brushPosition, Vector3 normal, float rotation, Vector3 size, Vector3 cameraPosition, Vector3 cameraDirection, bool isIso, Texture texture, Color color)
		{
			return false;
		}

		private void DrawSticker(TexturePaintData texturePaintData, RenderTexture target)
		{
		}
	}
}
