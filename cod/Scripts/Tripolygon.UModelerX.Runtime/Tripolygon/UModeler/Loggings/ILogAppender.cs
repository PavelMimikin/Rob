namespace Tripolygon.UModeler.Loggings
{
	public interface ILogAppender
	{
		void Append(UMLogInfo logInfo, AppendContext appendContext);
	}
}
