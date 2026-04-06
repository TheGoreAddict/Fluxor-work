using Fluxor;

namespace Fluxor_work.Data.Redux.State
{
    public record TimeTracking
    {
        public int SessionId { get; init; }
        public int RecordTrackingId { get; init; }
        public long TimeInSession { get; init; }
        public DateTime SessionStart { get; init; }
        public DateTime SessionEnd { get; init; }
    }

    public class TimeTrackingFeature : Feature<TimeTracking>
    {
        public override string GetName() => nameof(TimeTracking);

        protected override TimeTracking GetInitialState()
        {
            return new TimeTracking
            {
                SessionId = 0,
                RecordTrackingId = 0,
                TimeInSession = 0,
                SessionStart = DateTime.MinValue,
                SessionEnd = DateTime.MinValue
            };
        }
    }
}
