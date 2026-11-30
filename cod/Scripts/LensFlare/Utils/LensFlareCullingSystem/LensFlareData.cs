namespace Utils.LensFlareCullingSystem
{
	public struct LensFlareData
	{
		public bool Enabled;

		public float DefaultIntensity;

		public float CurrentIntensity;

		public LensFlareSettingsData Settings;

		public LensFlareData(LensFlareCullingView lensFlareCullingView, LensFlareSettingsData settings)
		{
			Enabled = false;
			DefaultIntensity = 0f;
			CurrentIntensity = 0f;
			Settings = default(LensFlareSettingsData);
		}
	}
}
