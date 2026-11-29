namespace Utils.LensFlareCullingSystem;

public struct LensFlareData(LensFlareCullingView lensFlareCullingView, LensFlareSettingsData settings)
{
	public bool Enabled = false;

	public float DefaultIntensity = 0f;

	public float CurrentIntensity = 0f;

	public LensFlareSettingsData Settings = default;
}
