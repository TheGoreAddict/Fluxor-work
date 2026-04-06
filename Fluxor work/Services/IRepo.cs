using Fluxor_work.Data.models.ReadOnly;

namespace Fluxor_work.Services
{
    public interface IRepo
    {
        public IReadOnlyList<Course> GetAllCourses();

        public Course? GetCourseById(int id);

        public IReadOnlyList<Collection> GetAllCollections();

        public IReadOnlyList<Collection> GetCollectionsByCourseId(int courseId);

        public Collection? GetCollectionById(int id);

        public IReadOnlyList<Record> GetAllRecords();

        public IReadOnlyList<Record> GetRecordsByCollectionId(int collectionId) =>
            GetCollectionById(collectionId)?.Records ?? new List<Record>();

        public Record? GetRecordById(int id) => GetAllRecords().FirstOrDefault(r => r.Id == id);
    }
}
