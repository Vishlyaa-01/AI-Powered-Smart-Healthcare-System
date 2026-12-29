
using System;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using SmartHealthcareWeb.Helpers;

namespace SmartHealthcareManagerSeeder
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(
                "SmartHealthcare Hospital Manager Seeder");

            const string email =
                "demo.manager01@example.com";

            const string fullName = "Priya Deshmukh";
            const string hospitalCode = "HOSP001";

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

                var hospitals = database
                    .GetCollection<BsonDocument>("Hospitals");

                var hospitalFilter =
                    Builders<BsonDocument>.Filter.Eq(
                        "hospitalCode", hospitalCode);

                var hospital = hospitals
                    .Find(hospitalFilter)
                    .FirstOrDefault();

                if (hospital == null)
                {
                    Console.WriteLine(
                        "Hospital HOSP001 not found.");
                    Console.ReadKey();
                    return;
                }

                if (hospital.Contains("managerUserId") &&
                    !hospital["managerUserId"].IsBsonNull)
                {
                    Console.WriteLine(
                        "This hospital already has a manager.");
                    Console.ReadKey();
                    return;
                }

                if (users.Find(
                    Builders<BsonDocument>.Filter.Eq(
                        "email", email)).Any())
                {
                    Console.WriteLine(
                        "Manager email already exists.");
                    Console.ReadKey();
                    return;
                }

                Console.Write("Enter Manager test password: ");
                string password = ReadPassword();

                if (password.Length < 12)
                {
                    Console.WriteLine(
                        "Password must contain at least 12 characters.");
                    Console.ReadKey();
                    return;
                }

                string hash =
                    PasswordHelper.HashPassword(password);

                ObjectId userId = ObjectId.GenerateNewId();
                ObjectId hospitalId =
                    hospital["_id"].AsObjectId;

                DateTime now = DateTime.UtcNow;

                var user = new BsonDocument
                {
                    { "_id", userId },
                    { "fullName", fullName },
                    { "email", email },
                    { "passwordHash", hash },
                    { "role", "HospitalManager" },
                    { "isActive", false },
                    { "isVerified", false },
                    { "createdAt", now },
                    { "updatedAt", now }
                };

                bool userCreated = false;
                bool managerLinked = false;

                try
                {
                    // Create inactive user first.
                    users.InsertOne(user);
                    userCreated = true;

                    // Link only if the hospital remains unassigned.
                    var managerFilter =
                        Builders<BsonDocument>.Filter.And(
                            Builders<BsonDocument>.Filter.Eq(
                                "_id", hospitalId),
                            Builders<BsonDocument>.Filter.Exists(
                                "managerUserId", false)
                        );

                    var linkResult = hospitals.UpdateOne(
                        managerFilter,
                        Builders<BsonDocument>.Update
                            .Set("managerUserId", userId)
                            .Set("updatedAt", DateTime.UtcNow));

                    if (linkResult.ModifiedCount != 1)
                    {
                        throw new Exception(
                            "Hospital could not be linked.");
                    }

                    managerLinked = true;

                    // Activate after successful hospital linking.
                    var activateResult = users.UpdateOne(
                        Builders<BsonDocument>.Filter.Eq(
                            "_id", userId),
                        Builders<BsonDocument>.Update
                            .Set("isActive", true)
                            .Set("updatedAt", DateTime.UtcNow));

                    if (activateResult.ModifiedCount != 1)
                    {
                        throw new Exception(
                            "Manager account could not be activated.");
                    }

                    Console.WriteLine();
                    Console.WriteLine(
                        "Hospital Manager created successfully!");
                    Console.WriteLine("Email: " + email);
                    Console.WriteLine(
                        "Hospital: SmartCare City Hospital");
                }
                catch
                {
                    // Best-effort cleanup of newly created data.
                    if (managerLinked)
                    {
                        hospitals.UpdateOne(
                            Builders<BsonDocument>.Filter.And(
                                Builders<BsonDocument>.Filter.Eq(
                                    "_id", hospitalId),
                                Builders<BsonDocument>.Filter.Eq(
                                    "managerUserId", userId)),
                            Builders<BsonDocument>.Update
                                .Unset("managerUserId"));
                    }

                    if (userCreated)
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
                    "Manager seeding failed: " + ex.Message);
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
