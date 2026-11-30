using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class TexturePaintTextPayload
	{
		public string textContent;

		public string textFontIdentifier;

		public int textFontSize;

		public bool textBold;

		public bool textItalic;

		public TextAnchor textAlignment;

		public Color textColor;

		public Vector4 textBoxRect;

		public TexturePaintTextPayload Clone()
		{
			return null;
		}
	}
}
