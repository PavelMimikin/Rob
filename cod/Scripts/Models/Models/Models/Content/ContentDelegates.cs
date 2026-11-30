namespace Models.Models.Content
{
	public static class ContentDelegates
	{
		public delegate bool TryParse<T>(byte[] bytes, out T content);
	}
}
