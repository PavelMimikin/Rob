namespace Models.Models.DescriptionModel;

public class DescriptionModel<T>
{
	public bool HasValue => false;

	public T Value { get; set; }
}
