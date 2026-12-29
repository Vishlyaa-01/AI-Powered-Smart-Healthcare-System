
using System;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using SmartHealthcareWeb.Helpers;

namespace SmartHealthcareAdminSeeder
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(
                "SmartHealthcare Admin Account Seeder");

            const string email =
                "demo.admin01@example.com";

            const string fullName =
                "SmartHealthcare Administrator";

            string username =
                Environment.GetEnvironmentVariable(
                    "SMARTHEALTHCARE_DB_USER",
                    EnvironmentVariableTarget.User);

            string dbPassword =
                Environment.GetEnvironmentVariable(
                    "SMARTHEALTHCARE_DB_PASSWORD",
                    EnvironmentVariableTarget.User);

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(dbPassword))
            {
                Console.WriteLine(
                    "MongoDB environment variables missing.");
                Console.ReadKey();
                return;
            }

            try
            {
                var settings = new MongoClientSettings
                {
                    Server = new MongoServerAddress(
                        "localhost", 27017),

                    Credential =
                        MongoCredential.CreateCredential(
                            "SmartHealthcareDB",
                            username,
                            dbPassword)
                };

                var client = new MongoClient(settings);

                var database = client.GetDatabase(
                    "SmartHealthcareDB");

                var users = database
                    .GetCollection<BsonDocument>("Users");

                var emailFilter =
                    Builders<BsonDocument>.Filter.Eq(
                        "email", email);

                if (users.Find(emailFilter).Any())
                {
                    Console.WriteLine(
                        "Admin email already exists.");
                    Console.ReadKey();
                    return;
                }

                Console.Write(
                    "Enter Admin test password: ");

                string password = ReadPassword();

                if (password.Length < 12)
                {
                    Console.WriteLine(
                        "Password must contain at least " +
                        "12 characters.");
                    Console.ReadKey();
                    return;
                }

                string passwordHash =
                    PasswordHelper.HashPassword(password);

                DateTime now = DateTime.UtcNow;

                var admin = new BsonDocument
                {
                    { "_id", ObjectId.GenerateNewId() },
                    { "fullName", fullName },
                    { "email", email },
                    { "passwordHash", passwordHash },
                    { "role", "Admin" },
                    { "isActive", true },
                    { "isVerified", true },
                    { "createdAt", now },
                    { "updatedAt", now }
                };

                users.InsertOne(admin);

                Console.WriteLine();
                Console.WriteLine(
                    "Admin account created successfully!");

                Console.WriteLine(
                    "Email: " + email);
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "Admin seeding failed: " + ex.Message);
            }

            Console.WriteLine(
                "Press any key to exit.");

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
