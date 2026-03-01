namespace OfficeSpaceApp.API.Settings;

public class MongoDbSettings
{
    public string ConnectionString { get; set; } = "mongodb://localhost:27017/";
    public string DatabaseName { get; set; } = "OfficeSpaceDB";
}
