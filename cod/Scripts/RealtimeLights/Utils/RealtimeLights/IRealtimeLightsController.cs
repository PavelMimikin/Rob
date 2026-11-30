namespace Utils.RealtimeLights
{
	public interface IRealtimeLightsController
	{
		void Register(RealtimeLight realtimeLight);

		void UnRegister(RealtimeLight realtimeLight);

		void UpdateDefaultIntensity(RealtimeLight realtimeLight);
	}
}
