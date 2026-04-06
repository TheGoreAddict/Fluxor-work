using Fluxor;
using Fluxor_work.Data.Redux.State;

namespace Fluxor_work.Data.Redux
{
    public static class CourseTrackingReducer
    {
        [ReducerMethod]
        public static CourseTracking OnSaveCourseTracking(CourseTracking state, SaveCourseData action)
        {
            return state with
            {
                CourseTrackingId =+ state.CourseTrackingId,
                CourseId = action.courseId,
                IsCertified = true,
                CertifiedDate = DateTime.Now
            };
        }
    }
}
