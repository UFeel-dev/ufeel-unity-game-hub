using System;

namespace GameHub.Platform
{
    public interface IHubLog
    {
        void Info(string message);

        void Warning(string message);

        void Failure(string message);

        void Exception(Exception exception);
    }
}
