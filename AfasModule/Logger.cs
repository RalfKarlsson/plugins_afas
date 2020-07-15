namespace AfasModule
{
    /// <summary>
    /// Compatibility shim
    /// </summary>
    internal class Logger : Afas.Core.ILogger
    {
        private readonly Integration.Logging.ILogger logger;

        public Logger(Integration.Logging.ILogger logger)
        {
            this.logger = logger;
        }

        public void Write(string message)
        {
            logger.Write(message);
        }
    }
}