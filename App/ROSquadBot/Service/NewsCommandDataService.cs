using ROTGBot.Contract.Model;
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

        public async Task<Contract.Model.NewsCommand> CreateNewsCommandAsync(NewsCommandCreator newsCommandCreator, CancellationToken token)
        {
            var allCommands = await _newsCommandRepo.GetAsync(new Db.Model.Filter<Db.Model.NewsCommand>()
            {
                Selector = s=>true
            },  token);

            var lastNumber = allCommands?.Max(s => s.Number) ?? 0;

            Db.Model.NewsCommand newsCommand = new Db.Model.NewsCommand()
            {
                BeginDate = newsCommandCreator.BeginDate,
                CreatedDate = DateTime.Now,
                CreatorId = newsCommandCreator.CreatorId,
                Description = newsCommandCreator.Description,
                EndDate = newsCommandCreator.EndDate,
                State = (int)NewsCommandState.New,
                Title = newsCommandCreator.Title,
                Type = (int)newsCommandCreator.Type,
                Number = lastNumber + 1
            };

            var result = await _newsCommandRepo.AddAsync(newsCommand, true, token);

            foreach(var message in newsCommandCreator.Messages)
            {
                await _newsCommandMessageRepo.AddAsync(new Db.Model.NewsCommandMessage()
                {
                    NewsId = result.Id,
                    TGMessageId = message.TGMessageId,
                    TextValue = message.TextValue
                }, true, token);
            }

            return new NewsCommand()
            {
                BeginDate = result.BeginDate,
                Id = result.Id,
                CreatedDate = result.CreatedDate,
                CreatorId = result.CreatorId,
                Description = result.Description,
                EndDate = result.EndDate,
                Number = result.Number,
                State = (NewsCommandState)result.State,
                Title = result.Title,
                Type = (NewsCommandType)result.Type
            };
        }
    }
}
