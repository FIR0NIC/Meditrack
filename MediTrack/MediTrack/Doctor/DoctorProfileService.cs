using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediTrack
{
    public record DoctorProfile(string Name, string Specialization, string ContactNo, string Email);

    public static class DoctorProfileService
    {
        private static IMongoCollection<BsonDocument> Users =>
            DatabaseService.GetDatabase().GetCollection<BsonDocument>("users");

        public static DoctorProfile Get(string userId)
        {
            if (!ObjectId.TryParse(userId, out var id)) return null;

            var user = Users.Find(Builders<BsonDocument>.Filter.Eq("_id", id)).FirstOrDefault();
            if (user == null || !user.Contains("doctorProfile")) return null;

            var p = user["doctorProfile"].AsBsonDocument;
            return new DoctorProfile(
                p.GetValue("name", "").AsString,
                p.GetValue("specialization", "").AsString,
                user.GetValue("contactNumber", "").AsString,
                p.GetValue("email", "").AsString);
        }

        public static void Save(string userId, DoctorProfile profile)
        {
            var update = Builders<BsonDocument>.Update
                .Set("doctorProfile.name", profile.Name)
                .Set("doctorProfile.specialization", profile.Specialization)
                .Set("doctorProfile.email", profile.Email)
                .Set("contactNumber", profile.ContactNo)
                .Set("updatedAt", DateTime.UtcNow);

            var result = Users.UpdateOne(
                Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(userId)), update);

            if (result.MatchedCount == 0)
                throw new InvalidOperationException("User account was not found.");
        }
        public static void SetAvailability(string userId, string status)
        {
            var result = Users.UpdateOne(
                Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(userId)),
                Builders<BsonDocument>.Update.Set("availability", status));

            if (result.MatchedCount == 0)
                throw new InvalidOperationException("User account was not found.");
        }

        public static string GetAvailability(string userId)
        {
            if (!ObjectId.TryParse(userId, out var id)) return "Available";

            var user = Users.Find(Builders<BsonDocument>.Filter.Eq("_id", id)).FirstOrDefault();
            return user?.GetValue("availability", "Available").AsString ?? "Available";
        }
    }
}


