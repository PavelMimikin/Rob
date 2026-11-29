using Framework.Async.Awaiter;
using Framework.Core.Unit;

namespace Framework.Core.File;

public interface IFile
{
	IAwaiter<byte[]> Load(string filePath);

	IAwaiter<Framework.Core.Unit.Unit> Save(string filePath, byte[] bytes);

	void Delete(string filePath);

	bool Exists(string filePath);
}
