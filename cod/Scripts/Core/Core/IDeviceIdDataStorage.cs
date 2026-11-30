using System;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Unit;

namespace Core
{
	public interface IDeviceIdDataStorage
	{
		IAwaiter<IEither<Exception, bool>> Exist();

		IAwaiter<IEither<Exception, string>> Load();

		IAwaiter<IEither<Exception, Unit>> Save(string deviceId);
	}
}
