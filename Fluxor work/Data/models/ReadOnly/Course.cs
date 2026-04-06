using System.Collections.Generic;

namespace Fluxor_work.Data.models.ReadOnly
{
    public class Course
    {
        public int Id { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public List<Collection> Collections { get; set; } = new();
    }
}
