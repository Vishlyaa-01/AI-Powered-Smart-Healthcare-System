
using System;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using SmartHealthcareWeb.Helpers;

namespace SmartHealthcareDoctorSeeder
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("SmartHealthcare Doctor Seeder");
            Console.WriteLine("-----------------------------");

            const string email =
                "demo.doctor01@example.com";

            const string fullName =
                "Dr. Aarav Sharma";

            const string doctorCode = "DOC001";

            const string licenseNumber =
                "TEST-LIC-DOC001";

            string username = Environment.GetEnvironmentVariable(
                "SMARTHEALTHCARE_DB_USER",
                EnvironmentVariableTarget.User);

            string dbPassword = Environment.GetEnvironmentVariable(
                "SMARTHEALTHCARE_DB_PASSWORD",
                EnvironmentVariableTarget.User);

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(dbPassword))
            {
                Console.WriteLine(
                    "MongoDB environment variables are missing.");
                Console.ReadKey();
                return;
            }

            try
            {
                var settings = new MongoClientSettings
                {
                    Server = new MongoServerAddress(
                        "localhost", 27017),

                    Credential = MongoCredential.CreateCredential(
                        "SmartHealthcareDB",
                        username,
                        dbPassword)
                };

                var client = new MongoClient(settings);

                var database = client.GetDatabase(
                    "SmartHealthcareDB");

                var users = database
                    .GetCollection<BsonDocument>("Users");

                var doctors = database
                    .GetCollection<BsonDocument>("Doctors");

                // Avoid duplicate demo accounts.
                if (users.Find(
                    Builders<BsonDocument>.Filter.Eq(
                        "email", email)).Any())
                {
                    Console.WriteLine(
                        "Doctor test email already exists.");
                    Console.ReadKey();
                    return;
                }

                if (doctors.Find(
                    Builders<BsonDocument>.Filter.Or(
                        Builders<BsonDocument>.Filter.Eq(
                            "doctorCode", doctorCode),
                        Builders<BsonDocument>.Filter.Eq(
                            "licenseNumber", licenseNumber)
                    )).Any())
                {
                    Console.WriteLine(
                        "Doctor code or license already exists.");
                    Console.ReadKey();
                    return;
                }

                Console.Write("Enter test Doctor password: ");
                string password = ReadPassword();

                if (password.Length < 12)
                {
                    Console.WriteLine(
                        "Use at least 12 characters.");
                    Console.ReadKey();
                    return;
                }

                string hashedPassword =
                    PasswordHelper.HashPassword(password);

                ObjectId userId = ObjectId.GenerateNewId();
                ObjectId doctorId = ObjectId.GenerateNewId();
                DateTime now = DateTime.UtcNow;

                var user = new BsonDocument
                {
                    { "_id", userId },
                    { "fullName", fullName },
                    { "email", email },
                    { "passwordHash", hashedPassword },
                    { "role", "Doctor" },
                    { "isActive", false },
                    { "isVerified", false },
                    { "createdAt", now },
                    { "updatedAt", now }
                };

                var doctor = new BsonDocument
                {
                    { "_id", doctorId },
                    { "userId", userId },
                    { "doctorCode", doctorCode },
                    { "fullName", fullName },
                    { "specialization", "General Medicine" },
                    { "licenseNumber", licenseNumber },
                    { "isVerified", false },
                    { "isAvailable", false },
                    { "createdAt", now },
                    { "updatedAt", now }
                };

                bool createdUser = false;
                bool createdDoctor = false;

                try
                {
                    // Create inactive account first.
                    users.InsertOne(user);
                    createdUser = true;

                    // Create linked Doctor profile.
                    doctors.InsertOne(doctor);
                    createdDoctor = true;

                    // Activate only after both documents exist.
                    var result = users.UpdateOne(
                        Builders<BsonDocument>.Filter.Eq(
                            "_id", userId),
                        Builders<BsonDocument>.Update
                            .Set("isActive", true)
                            .Set("updatedAt", DateTime.UtcNow));

                    if (result.ModifiedCount != 1)
                    {
                        throw new Exception(
                            "Could not activate Doctor account.");
                    }

                    Console.WriteLine();
                    Console.WriteLine(
                        "Doctor test account created successfully!");
                    Console.WriteLine("Email: " + email);
                    Console.WriteLine("Doctor Code: " + doctorCode);
                }
                catch
                {
                    // Best-effort cleanup of only newly
                    // created demo documents.
                    if (createdDoctor)
                    {
                        doctors.DeleteOne(
                            Builders<BsonDocument>.Filter.Eq(
                                "_id", doctorId));
                    }

                    if (createdUser)
                    {
                        users.DeleteOne(
                            Builders<BsonDocument>.Filter.Eq(
                                "_id", userId));
                    }

                    throw;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "Doctor seeding failed: " + ex.Message);
            }

            Console.WriteLine("Press any key to exit.");
            Console.ReadKey();
        }

        private static string ReadPassword()
        {
            var password = new StringBuilder();

            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.Enter)
                    break;

                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0)
                        password.Length--;
                    continue;
                }

                if (!char.IsControl(key.KeyChar))
                    password.Append(key.KeyChar);
            }

            Console.WriteLine();
            return password.ToString();
        }
    }
}
