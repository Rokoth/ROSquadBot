using Microsoft.EntityFrameworkCore;
using ROTGBot.Db.Context;
using ROTGBot.Db.Model;

namespace ROSquadBot
{
    public class ConfigDbProvider(Action<DbContextOptionsBuilder> options) : ConfigurationProvider
    {
        private readonly Action<DbContextOptionsBuilder> _options = options;

        public override void Load() => AddParameters(GetBuilderOptions(CreateBuilder()));

        private static DbContextOptionsBuilder<DbPgContext> CreateBuilder() => new();

        private DbContextOptions<DbPgContext> GetBuilderOptions(DbContextOptionsBuilder<DbPgContext> builder)
        {
            _options(builder);
            return builder.Options;
        }

        private void AddParameters(DbContextOptions<DbPgContext> options)
        {
            using var context = new DbPgContext(options);
            GetSettings(context).ForEach(AddParameter);
        }

        private void AddParameter(Settings item)
            => Data.Add(item.ParamName, item.ParamValue);

        private static List<Settings> GetSettings(DbPgContext context)
            => [.. context.Settings.AsNoTracking()];
    }
}
