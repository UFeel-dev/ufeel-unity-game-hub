using System;

namespace GameHub.Platform
{
    public sealed class ConsoleLog : IHubLog
    {
        public void Info(string message) => Console.WriteLine(message);

        public void Warning(string message) => Console.Error.WriteLine(message);

        public void Failure(string message) => Console.Error.WriteLine(message);

        public void Exception(Exception exception) => Console.Error.WriteLine(exception);
    }
}
