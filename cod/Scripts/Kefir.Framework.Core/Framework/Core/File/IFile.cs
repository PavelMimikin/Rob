using System.Runtime.CompilerServices;
using Framework.Async.Awaiter;
using Framework.Core.Unit;

namespace Framework.Core.File
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IFile
	{
		IAwaiter<byte[]> Load(string filePath);

		IAwaiter<Framework.Core.Unit.Unit> Save(string filePath, byte[] bytes);

		void Delete(string filePath);

		bool Exists(string filePath);
	}
}
