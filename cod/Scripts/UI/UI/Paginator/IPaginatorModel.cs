namespace UI.Paginator
{
	public interface IPaginatorModel
	{
		int PageIndex { get; }

		int TotalPages { get; }

		void Next();

		void Previous();

		void GoTo(int pageIndex);
	}
}
