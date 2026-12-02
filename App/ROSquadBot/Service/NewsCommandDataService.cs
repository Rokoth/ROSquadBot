using ROTGBot.Db.Interface;

namespace ROTGBot.Service
{
    public class NewsCommandDataService(IRepository<Db.Model.NewsCommand> newsCommandRepo,
        IRepository<Db.Model.NewsCommandMessage> newsCommandMessageRepo) : INewsCommandDataService
    {
        private readonly IRepository<Db.Model.NewsCommand> _newsCommandRepo = newsCommandRepo;
        private readonly IRepository<Db.Model.NewsCommandMessage> _newsCommandMessageRepo = newsCommandMessageRepo;

        public async Task<List<Contract.Model.NewsCommand>> GetActualNewsCommandsAsync(CancellationToken token)
        {

        }
    }
}
