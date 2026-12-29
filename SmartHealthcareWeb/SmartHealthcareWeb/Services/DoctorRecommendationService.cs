
using System;
using System.Collections.Generic;
using MongoDB.Driver;
using SmartHealthcareWeb.DataAccess;
using SmartHealthcareWeb.Models;

using DoctorModel = SmartHealthcareWeb.Models.Doctor;

namespace SmartHealthcareWeb.Services
{
    public class DoctorRecommendationService
    {
        public List<DoctorModel> GetMatchingDoctors(
            string specialization,
            int limit = 5)
        {
            if (string.IsNullOrWhiteSpace(specialization))
                throw new ArgumentException(
                    "A medical specialization is required.");

            if (limit < 1 || limit > 20)
                throw new ArgumentOutOfRangeException(
                    nameof(limit));

            var doctors = MongoDbContext.Database
                .GetCollection<DoctorModel>("Doctors");

            var filter = Builders<DoctorModel>.Filter.And(
                Builders<DoctorModel>.Filter.Eq(
                    d => d.IsVerified, true),
                Builders<DoctorModel>.Filter.Eq(
                    d => d.IsAvailable, true),
                Builders<DoctorModel>.Filter.Eq(
                    d => d.Specialization,
                    specialization.Trim())
            );


            var users = MongoDbContext.Database
                .GetCollection<User>("Users");

            var hospitals = MongoDbContext.Database
                .GetCollection<Hospital>("Hospitals");

            // Retrieve candidates before applying account checks.
            var candidates = doctors
                .Find(filter)
                .SortBy(d => d.FullName)
                .Limit(100)
                .ToList();

            // Check each Doctor's linked login account.
            var eligibleDoctors = new List<DoctorModel>();

            foreach (var doctor in candidates)
            {
                var linkedUser = users
                    .Find(u =>
                        u.Id == doctor.UserId &&
                        u.Role == "Doctor" &&
                        u.IsActive == true &&
                        u.IsVerified == true)
                    .FirstOrDefault();


                if (linkedUser == null)
                    continue;

                // Verify the Doctor's affiliated hospital.
                var linkedHospital = hospitals
                    .Find(h =>
                        h.Id == doctor.HospitalId &&
                        h.IsVerified == true)
                    .FirstOrDefault();

                // Exclude Doctors without a verified hospital.
                if (linkedHospital == null)
                    continue;

                eligibleDoctors.Add(doctor);


                if (eligibleDoctors.Count >= limit)
                    break;
            }

            return eligibleDoctors;

        }
    }
}
