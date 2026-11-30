namespace Models.Models.DescriptionModel
{
	public class DescriptionModel<T>
	{
		public bool HasValue
		{
			get
			{
				return false;
			}
		}

		public T Value { get; set; }
	}
}
