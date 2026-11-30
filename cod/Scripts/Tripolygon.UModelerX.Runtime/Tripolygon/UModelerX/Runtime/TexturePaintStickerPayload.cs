using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class TexturePaintStickerPayload
	{
		public Vector3 decalnormal;

		public Vector3 decalsize;

		public float decalrotation;

		public Vector3 decalposition;

		public Vector3 cameraposition;

		public Vector3 cameradirection;

		public bool iso;

		public float decalSizeAspectRatio;

		public TexturePaintStickerPayload Clone()
		{
			return null;
		}
	}
}
