
using System;
using System.Diagnostics;
using System.Linq;
using System.Net.Mail;
using System.Text.RegularExpressions;

using MongoDB.Bson;
using MongoDB.Driver;

using SmartHealthcareWeb.DataAccess;
using SmartHealthcareWeb.Helpers;
using SmartHealthcareWeb.Models;

using DoctorModel = SmartHealthcareWeb.Models.Doctor;

// Avoid conflict with the Patient namespace
using PatientModel = SmartHealthcareWeb.Models.Patient;

namespace SmartHealthcareWeb.Services
{
    public class RegistrationService
    {
        private readonly IMongoCollection<User> _users;
        private readonly IMongoCollection<PatientModel> _patients;
        private readonly IMongoCollection<DoctorModel> _doctors;
        private readonly IMongoCollection<Hospital> _hospitals;
        public RegistrationService()
        {
            _users = MongoDbContext.Database
                .GetCollection<User>("Users");

            _patients = MongoDbContext.Database
                .GetCollection<PatientModel>("Patients");

            _doctors = MongoDbContext.Database
                .GetCollection<DoctorModel>("Doctors");

            _hospitals = MongoDbContext.Database
                .GetCollection<Hospital>("Hospitals");
        }

        public string RegisterPatient(
            string fullName,
            string email,
            string phoneNumber,
            DateTime dateOfBirth,
            string gender,
            string password)
        {
            // Step 1: Normalize input
            fullName = (fullName ?? "").Trim();
            email = (email ?? "").Trim().ToLowerInvariant();
            phoneNumber = (phoneNumber ?? "").Trim();

            // Validate full name
            if (fullName.Length < 2 || fullName.Length > 100)
            {
                return "Please enter a valid full name.";
            }

            // Validate email
            if (email.Length == 0 || email.Length > 254)
            {
                return "Please enter a valid email address.";
            }

            try
            {
                var address = new MailAddress(email);

                if (address.Address != email)
                {
                    return "Please enter a valid email address.";
                }
            }
            catch (FormatException)
            {
                return "Please enter a valid email address.";
            }

            // Validate phone number
            if (!Regex.IsMatch(phoneNumber, @"^\+?[0-9]{10,15}$"))
            {
                return "Please enter a valid phone number.";
            }

            // Validate date of birth
            if (dateOfBirth.Date > DateTime.Today ||
                dateOfBirth.Date < new DateTime(1900, 1, 1))
            {
                return "Please enter a valid date of birth.";
            }

            // Validate gender
            string[] validGenders =
            {
                "Male",
                "Female",
                "Other",
                "Prefer not to say"
            };

            if (!validGenders.Contains(gender))
            {
                return "Please select a valid gender.";
            }

            // Step 2: Hash password
            string passwordHash;

            try
            {
                passwordHash = PasswordHelper.HashPassword(password);
            }
            catch (ArgumentException)
            {
                return "Password must contain at least 12 characters " +
                       "and must not exceed 72 UTF-8 bytes.";
            }

            try
            {
                // Step 3: Check for existing email
                var existingUser = _users
                    .Find(u => u.Email == email)
                    .FirstOrDefault();

                if (existingUser != null)
                {
                    return "This email address is already registered.";
                }

                // Step 4: Generate unique identifiers
                ObjectId userId = ObjectId.GenerateNewId();
                ObjectId patientId = ObjectId.GenerateNewId();

                DateTime now = DateTime.UtcNow;

                string patientCode =
                    "PAT" + patientId.ToString().ToUpperInvariant();

                // Step 5: Prepare Users document
                var user = new User
                {
                    Id = userId,
                    FullName = fullName,
                    Email = email,
                    PasswordHash = passwordHash,
                    Role = "Patient",

                    IsActive = false,
                    IsVerified = true,

                    CreatedAt = now,
                    UpdatedAt = now
                };

                // Step 6: Prepare Patients document
                var patient = new PatientModel
                {
                    Id = patientId,
                    UserId = userId,
                    PatientCode = patientCode,

                    FullName = fullName,
                    Email = email,
                    PhoneNumber = phoneNumber,
                    Gender = gender,

                    DateOfBirth = DateTime.SpecifyKind(
                        dateOfBirth.Date,
                        DateTimeKind.Utc),

                    CreatedAt = now,
                    UpdatedAt = now
                };

                // Step 7: Insert inactive account
                _users.InsertOne(user);

                // Step 8: Insert patient profile
                _patients.InsertOne(patient);

                // Step 9: Activate account
                var filter = Builders<User>.Filter.And(
                    Builders<User>.Filter.Eq(u => u.Id, userId),
                    Builders<User>.Filter.Eq(u => u.IsActive, false)
                );

                var update = Builders<User>.Update
                    .Set(u => u.IsActive, true)
                    .Set(u => u.UpdatedAt, DateTime.UtcNow);

                var result = _users.UpdateOne(filter, update);

                if (result.ModifiedCount != 1)
                {
                    throw new InvalidOperationException(
                        "Registration activation was not completed.");
                }

                return "SUCCESS:" + patientCode;
            }
            catch (MongoWriteException ex)
            {
                Debug.WriteLine(
                    "Registration database write failed: " + ex);

                if (ex.WriteError != null &&
                    ex.WriteError.Category ==
                        ServerErrorCategory.DuplicateKey)
                {
                    return "An account with these details may already exist.";
                }

                return "Registration could not be completed. " +
                       "Please contact support before retrying.";
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Registration failed: " + ex);

                return "Registration could not be completed. " +
                       "Please contact support before retrying.";
            }
        }

        public string RegisterDoctor(
            string fullName,
            string email,
            string phoneNumber,
            string gender,
            string qualification,
            string specialization,
            string licenseNumber,
            int experienceYears,
            ObjectId hospitalId,
            string password)
        {
            fullName = (fullName ?? "").Trim();
            email = (email ?? "").Trim().ToLowerInvariant();
            phoneNumber = (phoneNumber ?? "").Trim();
            qualification = (qualification ?? "").Trim();
            specialization = (specialization ?? "").Trim();
            licenseNumber = (licenseNumber ?? "").Trim();

            if (fullName.Length < 2 || fullName.Length > 100)
                return "Please enter a valid full name.";

            if (email.Length == 0 || email.Length > 254)
                return "Please enter a valid email address.";

            try
            {
                var address = new MailAddress(email);

                if (address.Address != email)
                    return "Please enter a valid email address.";
            }
            catch (FormatException)
            {
                return "Please enter a valid email address.";
            }

            if (!Regex.IsMatch(
                phoneNumber, @"^\+?[0-9]{10,15}$"))
                return "Please enter a valid phone number.";

            string[] validGenders =
            {
                "Male", "Female", "Other",
                "Prefer not to say"
            };

            if (!validGenders.Contains(gender))
                return "Please select a valid gender.";

            if (qualification.Length < 2 ||
                qualification.Length > 150 ||
                specialization.Length < 2 ||
                specialization.Length > 150)
                return "Please enter valid professional details.";

            if (licenseNumber.Length < 3 ||
                licenseNumber.Length > 100)
                return "Please enter a valid license number.";

            if (experienceYears < 0 || experienceYears > 70)
                return "Please enter valid years of experience.";

            if (hospitalId == ObjectId.Empty)
                return "Please select a hospital.";

            string passwordHash;

            try
            {
                passwordHash = PasswordHelper.HashPassword(password);
            }
            catch (ArgumentException)
            {
                return "Password must contain at least 12 characters " +
                       "and must not exceed 72 UTF-8 bytes.";
            }

            ObjectId userId = ObjectId.GenerateNewId();
            ObjectId doctorId = ObjectId.GenerateNewId();
            string doctorCode =
                "DOC" + doctorId.ToString().ToUpperInvariant();
            bool userInserted = false;
            bool doctorInserted = false;
            bool accountActivated = false;

            try
            {
                var existingUser = _users
                    .Find(u => u.Email == email)
                    .FirstOrDefault();

                if (existingUser != null)
                    return "This email is already registered.";

                var existingDoctor = _doctors
                    .Find(d => d.LicenseNumber == licenseNumber)
                    .FirstOrDefault();

                if (existingDoctor != null)
                    return "This medical license is already registered.";

                var hospital = _hospitals
                    .Find(h =>
                        h.Id == hospitalId &&
                        h.IsVerified)
                    .FirstOrDefault();

                if (hospital == null)
                    return "Please select a verified hospital.";

                DateTime now = DateTime.UtcNow;

                var user = new User
                {
                    Id = userId,
                    FullName = fullName,
                    Email = email,
                    PasswordHash = passwordHash,
                    Role = "Doctor",
                    IsActive = false,
                    IsVerified = false,
                    CreatedAt = now,
                    UpdatedAt = now
                };

                var doctor = new DoctorModel
                {
                    Id = doctorId,
                    UserId = userId,
                    DoctorCode = doctorCode,
                    FullName = fullName,
                    Email = email,
                    PhoneNumber = phoneNumber,
                    Gender = gender,
                    Qualification = new System.Collections.Generic.List<string>
            {
                qualification
            },
                    Specialization = specialization,
                    LicenseNumber = licenseNumber,
                    ExperienceYears = experienceYears,
                    HospitalId = hospital.Id,
                    IsVerified = false,
                    IsAvailable = false,
                    CreatedAt = now,
                    UpdatedAt = now
                };

                // Keep account inactive until profile is created.
                _users.InsertOne(user);
                userInserted = true;

                _doctors.InsertOne(doctor);
                doctorInserted = true;

                var activationFilter =
                    Builders<User>.Filter.And(
                        Builders<User>.Filter.Eq(
                            u => u.Id, userId),
                        Builders<User>.Filter.Eq(
                            u => u.IsActive, false));

                var activationUpdate =
                    Builders<User>.Update
                        .Set(u => u.IsActive, true)
                        .Set(u => u.UpdatedAt, DateTime.UtcNow);

                var activation = _users.UpdateOne(
                    activationFilter, activationUpdate);

                if (activation.ModifiedCount != 1)
                    throw new InvalidOperationException(
                        "Account activation failed.");

                accountActivated = true;

                return "SUCCESS:" + doctorCode;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    "Doctor registration failed: " + ex);

                // Best-effort cleanup for incomplete registration.
                // Never delete an account after successful activation.
                if (!accountActivated)
                {
                    try
                    {
                        if (doctorInserted)
                        {
                            _doctors.DeleteOne(
                                d => d.Id == doctorId &&
                                     d.UserId == userId);
                        }

                        if (userInserted)
                        {
                            _users.DeleteOne(
                                u => u.Id == userId &&
                                     !u.IsActive);
                        }
                    }
                    catch (Exception cleanupEx)
                    {
                        Debug.WriteLine(
                            "Doctor registration cleanup failed: " +
                            cleanupEx);
                    }
                }

                if (ex is MongoWriteException writeEx &&
                    writeEx.WriteError != null &&
                    writeEx.WriteError.Category ==
                        ServerErrorCategory.DuplicateKey)
                {
                    return "An account or medical license " +
                           "with these details may already exist.";
                }

                return "Doctor registration could not be completed. " +
                       "Please contact support before retrying.";
            }
        }

        public string RegisterHospital(
            string representativeName,
            string representativeEmail,
            string representativePhone,
            string hospitalName,
            string hospitalType,
            string registrationNumber,
            string hospitalEmail,
            string hospitalPhone,
            string addressLine,
            string city,
            string state,
            string postalCode,
            string password)
        {
            // Step 1: Normalize inputs.
            representativeName =
                (representativeName ?? "").Trim();

            representativeEmail =
                (representativeEmail ?? "")
                .Trim().ToLowerInvariant();

            representativePhone =
                (representativePhone ?? "").Trim();

            hospitalName =
                (hospitalName ?? "").Trim();

            hospitalType =
                (hospitalType ?? "").Trim();

            registrationNumber =
                (registrationNumber ?? "").Trim();

            hospitalEmail =
                (hospitalEmail ?? "")
                .Trim().ToLowerInvariant();

            hospitalPhone =
                (hospitalPhone ?? "").Trim();

            addressLine =
                (addressLine ?? "").Trim();

            city = (city ?? "").Trim();
            state = (state ?? "").Trim();
            postalCode = (postalCode ?? "").Trim();

            // Step 2: Validate representative.
            if (representativeName.Length < 2 ||
                representativeName.Length > 100)
            {
                return "Please enter a valid representative name.";
            }

            if (representativeEmail.Length == 0 ||
                representativeEmail.Length > 254)
            {
                return "Please enter a valid representative email.";
            }

            try
            {
                var emailAddress =
                    new MailAddress(representativeEmail);

                if (emailAddress.Address != representativeEmail)
                {
                    return "Please enter a valid representative email.";
                }
            }
            catch (FormatException)
            {
                return "Please enter a valid representative email.";
            }

            if (!Regex.IsMatch(
                representativePhone, @"^\+?[0-9]{10,15}$"))
            {
                return "Please enter a valid representative phone.";
            }

            // Step 3: Validate hospital details.
            if (hospitalName.Length < 3 ||
                hospitalName.Length > 200)
            {
                return "Please enter a valid hospital name.";
            }

            string[] validHospitalTypes =
            {
        "Government",
        "Private",
        "Trust",
        "Other"
    };

            if (!validHospitalTypes.Contains(hospitalType))
            {
                return "Please select a valid hospital type.";
            }

            if (registrationNumber.Length < 3 ||
                registrationNumber.Length > 100)
            {
                return "Please enter a valid hospital registration number.";
            }

            if (hospitalEmail.Length == 0 ||
                hospitalEmail.Length > 254)
            {
                return "Please enter a valid hospital email.";
            }

            try
            {
                var emailAddress =
                    new MailAddress(hospitalEmail);

                if (emailAddress.Address != hospitalEmail)
                {
                    return "Please enter a valid hospital email.";
                }
            }
            catch (FormatException)
            {
                return "Please enter a valid hospital email.";
            }

            if (!Regex.IsMatch(
                hospitalPhone, @"^\+?[0-9]{10,15}$"))
            {
                return "Please enter a valid hospital phone.";
            }

            if (addressLine.Length < 5 ||
                addressLine.Length > 300 ||
                city.Length < 2 ||
                city.Length > 100 ||
                state.Length < 2 ||
                state.Length > 100 ||
                !Regex.IsMatch(postalCode, @"^[0-9]{6}$"))
            {
                return "Please enter valid hospital address details.";
            }

            // Step 4: Hash password.
            string passwordHash;

            try
            {
                passwordHash =
                    PasswordHelper.HashPassword(password);
            }
            catch (ArgumentException)
            {
                return "Password must contain at least 12 characters " +
                       "and must not exceed 72 UTF-8 bytes.";
            }

            // Step 5: Prepare unique IDs.
            ObjectId userId = ObjectId.GenerateNewId();
            ObjectId hospitalId = ObjectId.GenerateNewId();
            string hospitalCode =
                "HOSP" + hospitalId.ToString().ToUpperInvariant();
            bool userInserted = false;
            bool hospitalInserted = false;
            bool accountActivated = false;

            try
            {
                // Check duplicate representative email.
                var existingUser = _users
                    .Find(u => u.Email == representativeEmail)
                    .FirstOrDefault();

                if (existingUser != null)
                {
                    return "This representative email is already registered.";
                }

                // Check duplicate hospital registration number.
                var existingHospital = _hospitals
                    .Find(h =>
                        h.RegistrationNumber == registrationNumber)
                    .FirstOrDefault();

                if (existingHospital != null)
                {
                    return "This hospital registration number " +
                           "is already registered.";
                }

                DateTime now = DateTime.UtcNow;

                // Step 6: Prepare HospitalManager account.
                var user = new User
                {
                    Id = userId,
                    FullName = representativeName,
                    Email = representativeEmail,
                    PasswordHash = passwordHash,
                    Role = "HospitalManager",
                    IsActive = false,
                    IsVerified = false,
                    CreatedAt = now,
                    UpdatedAt = now
                };

                // Step 7: Prepare hospital address.
                var hospitalAddress = new BsonDocument
        {
            { "street", addressLine },
            { "city", city },
            { "state", state },
            { "postalCode", postalCode },
            { "country", "India" }
        };

                // Step 8: Prepare Hospital profile.
                var hospital = new Hospital
                {
                    Id = hospitalId,

                    ManagerUserId = userId,
                    HospitalCode = hospitalCode,

                    HospitalName = hospitalName,
                    HospitalType = hospitalType,
                    RegistrationNumber = registrationNumber,

                    Email = hospitalEmail,
                    PhoneNumber = hospitalPhone,
                    Address = hospitalAddress,

                    AdminContactPerson = representativeName,

                    IsVerified = false,

                    CreatedAt = now,
                    UpdatedAt = now
                };

                // Step 9: Insert inactive representative account.
                _users.InsertOne(user);
                userInserted = true;

                // Step 10: Insert linked Hospital profile.
                _hospitals.InsertOne(hospital);
                hospitalInserted = true;

                // Step 11: Activate account after profile creation.
                var activationFilter =
                    Builders<User>.Filter.And(
                        Builders<User>.Filter.Eq(
                            u => u.Id, userId),

                        Builders<User>.Filter.Eq(
                            u => u.IsActive, false)
                    );

                var activationUpdate =
                    Builders<User>.Update
                        .Set(u => u.IsActive, true)
                        .Set(u => u.UpdatedAt, DateTime.UtcNow);

                var activation =
                    _users.UpdateOne(
                        activationFilter,
                        activationUpdate);

                if (activation.ModifiedCount != 1)
                {
                    throw new InvalidOperationException(
                        "Hospital account activation failed.");
                }
                accountActivated = true;

                return "SUCCESS:" + hospitalCode;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    "Hospital registration failed: " + ex);

                // Best-effort cleanup of incomplete registration.
                if (!accountActivated)
                {
                    try
                    {
                        if (hospitalInserted)
                        {
                            _hospitals.DeleteOne(
                                h => h.Id == hospitalId &&
                                     h.ManagerUserId == userId);
                        }

                        if (userInserted)
                        {
                            _users.DeleteOne(
                                u => u.Id == userId &&
                                     !u.IsActive);
                        }
                    }
                    catch (Exception cleanupEx)
                    {
                        Debug.WriteLine(
                            "Hospital registration cleanup failed: " +
                            cleanupEx);
                    }
                }

                if (ex is MongoWriteException writeEx &&
                    writeEx.WriteError != null &&
                    writeEx.WriteError.Category ==
                        ServerErrorCategory.DuplicateKey)
                {
                    return "An account or hospital with these " +
                           "details may already exist.";
                }

                return "Hospital registration could not be completed. " +
                       "Please contact support before retrying.";
            }
        }


    }
}
