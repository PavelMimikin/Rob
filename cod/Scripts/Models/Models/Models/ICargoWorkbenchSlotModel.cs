namespace Models.Models
{
	public interface ICargoWorkbenchSlotModel
	{
		bool IsEmpty { get; }

		long EndTs { get; }

		bool InProcess(long time);
	}
}
