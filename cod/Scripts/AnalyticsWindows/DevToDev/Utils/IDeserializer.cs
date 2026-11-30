namespace DevToDev.Utils
{
	internal interface IDeserializer<out T>
	{
		T Deserialize(string json);
	}
}
