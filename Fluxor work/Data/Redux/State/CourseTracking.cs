using Fluxor;

namespace Fluxor_work.Data.Redux.State
{
    public record CourseTracking
    {
        public int CourseTrackingId { get; init; }
        public int CourseId { get; init; }
        public bool IsCertified { get; init; }
        public DateTime CertifiedDate { get; init; }
    }

    public class CourseTrackingFeature :Feature<CourseTracking>
    {
        public override string GetName() => nameof(CourseTracking);

        protected override CourseTracking GetInitialState()
        {
            return new CourseTracking
            {
                CourseId = 0,
                CourseTrackingId = 0,
                IsCertified = false,
                CertifiedDate = DateTime.MinValue
            };
        }
    }
}
