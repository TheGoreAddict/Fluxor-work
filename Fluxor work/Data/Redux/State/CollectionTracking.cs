using Fluxor;

namespace Fluxor_work.Data.Redux.State
{
    public record CollectionTracking
    {
        public int CollectionTrackingId {  get; init; }
        public int CollectionId { get; init; }
        public bool IsCertified { get; init; }
        public DateTime CertifiedDate { get; init; }
    }
    public class CollectionTrckingFeature : Feature<CollectionTracking>
    {
        public override string GetName() => nameof(CollectionTracking);

        protected override CollectionTracking GetInitialState()
        {
            return new CollectionTracking
            {
                CollectionId = 0,
                CollectionTrackingId = 0,
                IsCertified = false,
                CertifiedDate = DateTime.MinValue
            };
        }
    }
}
