namespace Models.References.Car;

public class CarControlOwnerDescription
{
	public static CarControlOwnerDescription Empty { get; }

	public static CarControlOwnerDescription Driver { get; }

	public static CarControlOwnerDescription Parking { get; }

	private CarControlOwnerDescription()
	{
	}
}
