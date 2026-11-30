namespace UnityEngine.Rendering
{
	public interface IDebugDisplaySettingsQuery
	{
		bool AreAnySettingsActive { get; }

		bool IsPostProcessingAllowed
		{
			get
			{
				return false;
			}
		}

		bool IsLightingActive
		{
			get
			{
				return false;
			}
		}

		bool TryGetScreenClearColor(ref Color color)
		{
			return false;
		}
	}
}
