namespace Tripolygon.UModelerX.Runtime.MessagePack
{
	public interface IMessagePackSerializationCallbackReceiver
	{
		void OnBeforeSerialize();

		void OnAfterDeserialize();
	}
}
