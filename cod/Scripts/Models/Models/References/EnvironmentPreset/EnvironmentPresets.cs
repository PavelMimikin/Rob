using System.Collections.Generic;

namespace Models.References.EnvironmentPreset
{
	public class EnvironmentPresets<T>
	{
		private readonly Dictionary<string, T> _presetByEnvironment;

		private readonly T _defaultPreset;

		private T _currentPreset;

		public T CurrentPreset
		{
			get
			{
				return default(T);
			}
		}

		public EnvironmentPresets(Dictionary<string, T> presetByEnvironment, T defaultPreset)
		{
		}

		public void SetPresetByEnvironment(string environment)
		{
		}
	}
}
