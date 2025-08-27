using AssetStudio;
using NLogLogger = NLog.Logger;

namespace UnityAssetStudio.Exporters.Spine.CLI
{
    public sealed class CliLogger : ILogger
    {
        private readonly NLogLogger _logger;

        public CliLogger(NLogLogger logger)
        {
            _logger = logger;
        }

        void ILogger.Log(LoggerEvent loggerEvent, string message)
        {
            switch (loggerEvent)
            {
                case LoggerEvent.Verbose:
                    _logger.Trace(message);
                    break;
                case LoggerEvent.Debug:
                    _logger.Debug(message);
                    break;
                case LoggerEvent.Info:
                    _logger.Info(message);
                    break;
                case LoggerEvent.Warning:
                    _logger.Warn(message);
                    break;
                case LoggerEvent.Error:
                    _logger.Error(message);
                    break;
                default:
                    break;
            }
        }
    }
}
