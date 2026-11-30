namespace Models.Models.PrimitiveModel
{
	public class NoReplicationPrimitiveModel<T> : IPrimitiveModel<T>
	{
		public T Value { get; set; }
	}
}
