using System.Collections.Generic;
using System.Linq;
using Fluxor_work.Data.models.ReadOnly;

namespace Fluxor_work.Services
{
    public class MockRepository : IRepo
    {
        private readonly List<Course> _courses;

        public MockRepository()
        {
            _courses = new List<Course>
            {
                new Course
                {
                    Id = 1,
                    CourseName = "Introduction to Blazor",
                    Collections = new List<Collection>
                    {
                        new Collection
                        {
                            Id = 1,
                            Name = "Getting Started",
                            Records = new List<Record>
                            {
                                new Record { Id = 1, Name = "What is Blazor?", CollectionId = 1, Display = "Overview of Blazor" },
                                new Record { Id = 2, Name = "Project Setup", CollectionId = 1, Display = "Create your first Blazor app" }
                            }
                        },
                        new Collection
                        {
                            Id = 2,
                            Name = "Components",
                            Records = new List<Record>
                            {
                                new Record { Id = 3, Name = "Component Basics", CollectionId = 2, Display = "Building components" },
                                new Record { Id = 4, Name = "Lifecycle", CollectionId = 2, Display = "Component lifecycle methods" }
                            }
                        }
                    }
                },
                new Course
                {
                    Id = 2,
                    CourseName = "Advanced .NET",
                    Collections = new List<Collection>
                    {
                        new Collection
                        {
                            Id = 3,
                            Name = "Performance",
                            Records = new List<Record>
                            {
                                new Record { Id = 5, Name = "Profiling", CollectionId = 3, Display = "Measure performance" },
                                new Record { Id = 6, Name = "Caching", CollectionId = 3, Display = "Improve response times" }
                            }
                        },
                        new Collection
                        {
                            Id = 4,
                            Name = "Security",
                            Records = new List<Record>
                            {
                                new Record { Id = 7, Name = "Authentication", CollectionId = 4, Display = "Auth schemes" },
                                new Record { Id = 8, Name = "Authorization", CollectionId = 4, Display = "Policy-based auth" }
                            }
                        }
                    }
                }
            };
        }

        public IReadOnlyList<Course> GetAllCourses() => _courses;

        public Course? GetCourseById(int id) => _courses.FirstOrDefault(c => c.Id == id);

        public IReadOnlyList<Collection> GetAllCollections() => _courses.SelectMany(c => c.Collections).ToList();

        public IReadOnlyList<Collection> GetCollectionsByCourseId(int courseId) =>
            _courses.FirstOrDefault(c => c.Id == courseId)?.Collections ?? new List<Collection>();

        public Collection? GetCollectionById(int id) => GetAllCollections().FirstOrDefault(c => c.Id == id);

        public IReadOnlyList<Record> GetAllRecords() => GetAllCollections().SelectMany(c => c.Records).ToList();

        public IReadOnlyList<Record> GetRecordsByCollectionId(int collectionId) =>
            GetCollectionById(collectionId)?.Records ?? new List<Record>();

        public Record? GetRecordById(int id) => GetAllRecords().FirstOrDefault(r => r.Id == id);
    }
}
