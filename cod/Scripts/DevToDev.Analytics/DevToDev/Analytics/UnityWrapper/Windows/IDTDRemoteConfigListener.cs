namespace DevToDev.Analytics.UnityWrapper.Windows
{
	public interface IDTDRemoteConfigListener
	{
		void OnChanged(DTDRemoteConfigUpdate update);

		void OnDeleteExperimentConfig();
	}
}
