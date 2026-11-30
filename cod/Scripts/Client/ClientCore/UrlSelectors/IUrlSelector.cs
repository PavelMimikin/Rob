namespace ClientCore.UrlSelectors
{
	public interface IUrlSelector
	{
		string Get();

		void Next();
	}
}
