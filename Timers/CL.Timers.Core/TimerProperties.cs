using Serilog;

namespace CL.Timers.Core
{
    public class TimerProperties
    {
        private readonly string _site;
        private readonly ILogger _logger;
        public TimerProperties(string site,ILogger logger)
        {
            _site = site;
            _logger = logger;
        }
        public ILogger GetLogger()
        {
            return _logger;
        }
    }
}
