
using System;
using MongoDB.Bson;
using MongoDB.Driver;

namespace SmartHealthcareWeb.DataAccess
{
    public static class MongoDbContext
    {
        private const string DatabaseName = "SmartHealthcareDB";

        private static readonly Lazy<MongoClient> Client =
            new Lazy<MongoClient>(CreateClient);

        private static MongoClient CreateClient()
        {
            string username = Environment.GetEnvironmentVariable(
                "SMARTHEALTHCARE_DB_USER");

            string password = Environment.GetEnvironmentVariable(
                "SMARTHEALTHCARE_DB_PASSWORD");

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    "MongoDB environment variables are missing.");
            }

            var settings = MongoClientSettings.FromConnectionString(
                "mongodb://127.0.0.1:27017/?directConnection=true");

            settings.Credential = MongoCredential.CreateCredential(
                DatabaseName,
                username,
                password
            );

            settings.ServerSelectionTimeout =
                TimeSpan.FromSeconds(5);

            return new MongoClient(settings);
        }

        public static IMongoDatabase Database
        {
            get
            {
                return Client.Value.GetDatabase(DatabaseName);
            }
        }

        public static bool TestConnection()
        {
            var command = new BsonDocument("ping", 1);

            Database.RunCommand<BsonDocument>(command);

            return true;
        }
    }
}
