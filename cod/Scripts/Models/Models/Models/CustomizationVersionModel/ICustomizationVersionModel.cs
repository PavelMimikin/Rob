namespace Models.Models.CustomizationVersionModel
{
	public interface ICustomizationVersionModel
	{
		int Version { get; }

		void Inc();

		void Clear();
	}
}
