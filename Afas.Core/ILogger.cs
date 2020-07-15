namespace Afas.Core
{
    /// <summary>
    /// Copy of Integration.Logging.ILogger but without dependency on .NET Framework
    /// </summary>
    public interface ILogger
    {
        void Write(string message);
    }
}