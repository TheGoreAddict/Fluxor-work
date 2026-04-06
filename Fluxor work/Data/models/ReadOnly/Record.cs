namespace Fluxor_work.Data.models.ReadOnly
{
    public class Record
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int CollectionId { get; set; }
        public string Display { get; set; } = string.Empty;
    }
}
