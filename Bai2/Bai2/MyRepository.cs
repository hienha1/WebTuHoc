namespace Bai2
{
    public class MyRepository : Repository
    {
        private readonly ILogger<MyRepository> logger;
        public MyRepository(ILogger<MyRepository> logger)
        {
            this.logger = logger;
            logger.LogInformation("New MyRepository");
        }
        public string getById(string id)
        {
            return " ID" + id;
        }
    }
}
