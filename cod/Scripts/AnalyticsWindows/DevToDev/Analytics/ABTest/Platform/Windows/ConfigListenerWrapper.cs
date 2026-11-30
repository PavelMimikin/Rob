using DevToDev.Analytics.UnityWrapper.Windows;

namespace DevToDev.Analytics.ABTest.Platform.Windows
{
	internal class ConfigListenerWrapper : DevToDev.Analytics.UnityWrapper.Windows.IDTDRemoteConfigListener
	{
		private static IDTDRemoteConfigListener internalListener;

		public ConfigListenerWrapper(IDTDRemoteConfigListener listener)
		{
		}

		public void OnChanged(DTDRemoteConfigUpdate update)
		{
		}

		public void OnDeleteExperimentConfig()
		{
		}

		private static DTDRemoteConfigSource ConvertSource(DevToDev.Analytics.UnityWrapper.Windows.DTDRemoteConfigSource source)
		{
			return DTDRemoteConfigSource.Undefined;
		}
	}
}
