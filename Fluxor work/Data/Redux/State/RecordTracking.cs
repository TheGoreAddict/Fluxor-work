using Fluxor;

namespace Fluxor_work.Data.Redux.State
{
    public record RecordTracking
    {
        public int RecordTrackingId { get; init; }
        public int RecordId { get; init; }
        public bool IsCertified { get; init; }
        public DateTime DateCertified { get; init; }
    }

    public class  RecordTrackingFeature : Feature<RecordTracking>
    {
        public override string GetName() => nameof(RecordTracking);

        protected override RecordTracking GetInitialState()
        {
            return new RecordTracking
            {
                RecordId = 0,
                RecordTrackingId = 0,
                IsCertified = false,
                DateCertified = DateTime.MinValue
            };
        }
    }
}
