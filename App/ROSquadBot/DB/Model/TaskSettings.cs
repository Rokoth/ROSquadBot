using ROTGBot.Db.Attributes;

namespace ROTGBot.Db.Model
{
    [TableName("tasksettings")]
    public class TaskSettings
    {
        [ColumnName("id")]
        public int Id { get; set; }

        [ColumnName("schedule")]
        public string Schedule { get; set; } = "";

        [ColumnName("task_type")]
        public int TaskType { get; set; }

        [ColumnName("task_param")]
        public Guid? TaskParam { get; set; }
    }
}