
using System;
using System.Linq;
using MongoDB.Bson;
using MongoDB.Driver;
using SmartHealthcareWeb.DataAccess;
using SmartHealthcareWeb.Helpers;
using SmartHealthcareWeb.Models;

using PatientModel = SmartHealthcareWeb.Models.Patient;
using DoctorModel = SmartHealthcareWeb.Models.Doctor;

namespace SmartHealthcareWeb.Services
{
    public class AuthenticationService
    {
        private readonly IMongoCollection<User> _users;

        public AuthenticationService()
        {
            _users = MongoDbContext.Database
                .GetCollection<User>("Users");
        }

        public User AuthenticateUser(
            string identifier,
            string password)
        {
            identifier = (identifier ?? "")
                .Trim()
                .ToUpperInvariant();

            if (string.IsNullOrWhiteSpace(identifier) ||
                string.IsNullOrEmpty(password))
            {
                return null;
            }

            // Prevent unnecessarily large lookup input.
            if (identifier.Length > 254)
            {
                return null;
            }

            ObjectId linkedUserId = ObjectId.Empty;
            string expectedRole = null;

            // Patient login
            if (identifier.StartsWith("PAT"))
            {
                var patients = MongoDbContext.Database
                    .GetCollection<PatientModel>("Patients");

                var patient = patients
                    .Find(p => p.PatientCode == identifier)
                    .FirstOrDefault();

                if (patient == null)
                    return null;

                linkedUserId = patient.UserId;
                expectedRole = "Patient";
            }
            // Doctor login
            else if (identifier.StartsWith("DOC"))
            {
                var doctors = MongoDbContext.Database
                    .GetCollection<DoctorModel>("Doctors");

                var doctor = doctors
                    .Find(d => d.DoctorCode == identifier)
                    .FirstOrDefault();

                if (doctor == null)
                    return null;

                linkedUserId = doctor.UserId;
                expectedRole = "Doctor";
            }
            // Hospital Manager login
            else if (identifier.StartsWith("HOSP"))
            {
                var hospitals = MongoDbContext.Database
                    .GetCollection<Hospital>("Hospitals");

                var hospital = hospitals
                    .Find(h => h.HospitalCode == identifier)
                    .FirstOrDefault();

                if (hospital == null ||
                    !hospital.ManagerUserId.HasValue)
                {
                    return null;
                }

                linkedUserId =
                    hospital.ManagerUserId.Value;

                expectedRole = "HospitalManager";
            }
            // Admin retains email login.
            else if (identifier.Contains("@"))
            {
                string email =
                    identifier.ToLowerInvariant();

                var admin = _users
                    .Find(u =>
                        u.Email == email &&
                        u.Role == "Admin")
                    .FirstOrDefault();

                if (admin == null)
                    return null;

                linkedUserId = admin.Id;
                expectedRole = "Admin";
            }
            else
            {
                return null;
            }

            // Retrieve the linked account.
            var user = _users
                .Find(u => u.Id == linkedUserId)
                .FirstOrDefault();

            if (user == null ||
                !user.IsActive ||
                user.Role != expectedRole)
            {
                return null;
            }

            // Verify the original BCrypt password.
            bool validPassword =
                PasswordHelper.VerifyPassword(
                    password,
                    user.PasswordHash);

            if (!validPassword)
            {
                return null;
            }

            // Update last successful login timestamp.
            var update = Builders<User>.Update
                .Set(u => u.LastLoginAt, DateTime.UtcNow);

            _users.UpdateOne(
                u => u.Id == user.Id,
                update);

            return user;
        }
    }
}
