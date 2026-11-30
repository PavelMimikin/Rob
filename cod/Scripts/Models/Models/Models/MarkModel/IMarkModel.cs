using Models.References;

namespace Models.Models.MarkModel
{
	public interface IMarkModel
	{
		MarkDescription Description { get; }

		long Ts { get; }

		bool IsActive { get; }

		void Clear();
	}
}
