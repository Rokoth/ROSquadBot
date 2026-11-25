using Microsoft.Extensions.Configuration;
using ROTGBot.Service;
using Moq;
using Telegram.BotAPI.GettingUpdates;
using Microsoft.Extensions.Logging;
using Telegram.BotAPI.AvailableTypes;

namespace XUnitTests
{
    public class TelegramMessageHandlerTests
    {
        private IConfiguration configuration;

        public TelegramMessageHandlerTests()
        {
            ConfigurationBuilder builder = new ConfigurationBuilder();
            builder.AddJsonFile("appsettings.json");
            configuration = builder.Build();
        }

        
        /// <summary>
        /// 0.0.10.2.2
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task HandleUpdates_Success_Async()
        {            
            var wrapperService = new Mock<ITelegramBotWrapper>();            
            var userDataService = new Mock<IUserDataService>();            
            var configuration = new Mock<IConfiguration>();
            var logger = new Mock<ILogger<TelegramMessageHandler>>();
            //var messageHandler = new Mock<IHandler<Message>>();
            //var callbackHandler = new Mock<IHandler<CallbackQuery>>();
            //var sendmessageWrapper = new Mock<ISendMessageWrapper>();
            //var dataHandler = new Mock<IDataHandler>();

            wrapperService.Setup(s => s.GetUpdatesAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(() => [
                    new Update()
                    {
                        UpdateId = 4
                    }
                ]);

            var tgMainService = new TelegramMessageHandler(
                logger.Object,                
                userDataService.Object,
                configuration.Object,
                wrapperService.Object);

            //todo: test concept
            var result = await tgMainService.HandleUpdates(
            [
                new Update()
                {
                    Message = new Message() { },
                    UpdateId = 1
                }
            ], CancellationToken.None);

            Assert.True(result);
        }        
        
    }
}