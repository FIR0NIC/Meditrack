using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediTrack
{
    public class DoctorProfile
    {
        public string Name;
        public string Specialization;
        public string ContactNo;
        public string Email;
    }
    public static class ProfileStore
    {
        private static readonly Dictionary<string, DoctorProfile> _profiles =
            new Dictionary<string, DoctorProfile>();

        public static void Save(string userId, DoctorProfile profile)
        {
            if (userId == null) return;
            _profiles[userId] = profile;
        }

        public static DoctorProfile Get(string userId)
        {
            if (userId == null) return null;
            return _profiles.TryGetValue(userId, out var p) ? p : null;
        }
    }
}

