using System.Collections.Generic;

namespace TMPro;

internal class TMP_DynamicFontAssetUtilities
{
	public struct FontReference(string fontFilePath, string faceNameAndStyle, int index)
	{
		public string familyName = null;

		public string styleName = null;

		public int faceIndex = 0;

		public string filePath = null;

		public ulong hashCode = 0uL;
	}

	private static TMP_DynamicFontAssetUtilities s_Instance;

	private Dictionary<ulong, FontReference> s_SystemFontLookup;

	private string[] s_SystemFontPaths;

	private uint s_RegularStyleNameHashCode;

	private void InitializeSystemFontReferenceCache()
	{
	}

	public static bool TryGetSystemFontReference(string familyName, out FontReference fontRef)
	{
		fontRef = default;
		return false;
	}

	public static bool TryGetSystemFontReference(string familyName, string styleName, out FontReference fontRef)
	{
		fontRef = default;
		return false;
	}

	private bool TryGetSystemFontReferenceInternal(string familyName, string styleName, out FontReference fontRef)
	{
		fontRef = default;
		return false;
	}
}
