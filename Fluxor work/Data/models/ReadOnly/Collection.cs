using System.Collections.Generic;

namespace Fluxor_work.Data.models.ReadOnly
{
    public class Collection
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<Record> Records { get; set; } = new();
    }
}
