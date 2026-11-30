namespace UnityEngine.Rendering.Universal
{
	[GenerateHLSL(PackingRules.Exact, true, false, false, 1, false, false, false, -1, ".\\Packages\\com.unity.render-pipelines.universal\\ShaderLibrary\\Debug\\DebugViewEnums.cs")]
	public enum HDRDebugMode
	{
		None = 0,
		GamutView = 1,
		GamutClip = 2,
		ValuesAbovePaperWhite = 3
	}
}
