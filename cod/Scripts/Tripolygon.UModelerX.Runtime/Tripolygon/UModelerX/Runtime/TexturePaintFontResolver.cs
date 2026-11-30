using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public static class TexturePaintFontResolver
	{
		private static readonly Dictionary<string, Font> fontLoadCache;

		public static Func<string, Font> EditorFontLoader;

		public static Font LoadFont(string fontIdentifier)
		{
			return null;
		}

		private static Font LoadFontWithoutCache(string fontIdentifier)
		{
			return null;
		}
	}
}
