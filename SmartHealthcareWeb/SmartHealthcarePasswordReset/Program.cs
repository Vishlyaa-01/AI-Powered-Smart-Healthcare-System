
using System;
using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using SmartHealthcareWeb.Helpers;

namespace SmartHealthcarePasswordReset
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(
                "SmartHealthcare - Local Test Password Reset");

            Console.WriteLine(
                "Only use this for your fictional test account.");

            Console.Write("Patient email: ");
            string email = (Console.ReadLine() ?? "")
                .Trim()
                .ToLowerInvariant();

            Console.Write("New password: ");
            string password = ReadHiddenPassword();

            try
            {
                string username =
                    Environment.GetEnvironmentVariable(
                        "SMARTHEALTHCARE_DB_USER");

                string dbPassword =
                    Environment.GetEnvironmentVariable(
                        "SMARTHEALTHCARE_DB_PASSWORD");

                if (string.IsNullOrWhiteSpace(username) ||
                    string.IsNullOrWhiteSpace(dbPassword))
                {
                    throw new InvalidOperationException(
                        "Database environment variables are missing.");
                }

                var settings =
                    MongoClientSettings.FromConnectionString(
                        "mongodb://127.0.0.1:27017/" +
                        "?directConnection=true");

                settings.Credential =
                    MongoCredential.CreateCredential(
                        "SmartHealthcareDB",
                        username,
                        dbPassword);

                settings.ServerSelectionTimeout =
                    TimeSpan.FromSeconds(5);

                var client = new MongoClient(settings);

                var database =
                    client.GetDatabase("SmartHealthcareDB");

                var users =
                    database.GetCollection<BsonDocument>("Users");

                var filter = Builders<BsonDocument>.Filter.And(
                    Builders<BsonDocument>.Filter.Eq(
                        "email", email),
                    Builders<BsonDocument>.Filter.Eq(
                        "role", "Patient")
                );

                var user = users.Find(filter).FirstOrDefault();

                if (user == null)
                {
                    Console.WriteLine(
                        "Patient account not found.");
                    return;
                }

                Console.Write(
                    "Type RESET to confirm: ");

                if (Console.ReadLine() != "RESET")
                {
                    Console.WriteLine("Cancelled.");
                    return;
                }

                // Reuse the application's password helper.
                string newHash =
                    PasswordHelper.HashPassword(password);

                // Update only the passwordHash field.
                var update = Builders<BsonDocument>.Update
                    .Set("passwordHash", newHash);

                var result = users.UpdateOne(filter, update);

                if (result.MatchedCount == 1 &&
                    result.ModifiedCount == 1)
                {
                    Console.WriteLine(
                        "Test password reset successful!");
                }
                else
                {
                    Console.WriteLine(
                        "Password reset was not confirmed.");
                }
            }
            catch (Exception)
            {
                Console.WriteLine(
                    "Password reset failed. Check account, " +
                    "password requirements and database connection.");
            }
            finally
            {
                password = null;
            }

            Console.WriteLine("Press Enter to exit.");
            Console.ReadLine();
        }

        private static string ReadHiddenPassword()
        {
            var value = new StringBuilder();

            while (true)
            {
                var key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    break;
                }

                if (key.Key == ConsoleKey.Backspace)
                {
                    if (value.Length > 0)
                    {
                        value.Length--;
                    }
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    value.Append(key.KeyChar);
                }
            }

            return value.ToString();
        }
    }
}
