namespace Tripolygon.UModelerX.Runtime
{
	public interface UMXDataPackSerializer<U>
	{
		internal void Serialize(U runtimeData);

		internal void Deserialize(out U runtimeData);
	}
}
