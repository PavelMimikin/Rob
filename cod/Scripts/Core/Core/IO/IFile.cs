using System;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Unit;

namespace Core.IO
{
	public interface IFile
	{
		IAwaiter<IEither<Exception, Unit>> Save(string path, byte[] data);

		IAwaiter<IEither<Exception, Unit>> Delete(string path);

		IAwaiter<IEither<Exception, byte[]>> Load(string path);

		IAwaiter<IEither<Exception, bool>> Exist(string path);
	}
}
