using Hestia.Services;

namespace Hestia
{
    public partial class MainForm : Form
    {

        private readonly HestiaService _service = new();

        private int _selectedGameId = -1;
        public MainForm()
        {
            InitializeComponent();

        }
        private void LoadGames()
        {
            var games = _service.GetGames();

            var combo = cBox_game;
            combo.Items.Clear();

            foreach (var g in games)
            {
                combo.Items.Add($"{g.Id}:{g.Name}");
            }
        }

        private void LoadTasks()
        {
            var list = lbox_taskList;
            list.Items.Clear();

            if (_selectedGameId == -1) return;

            var tasks = _service.GetTasks(_selectedGameId);

            foreach (var t in tasks)
            {
                list.Items.Add($"{t.Id}:{t.Name} {(t.IsDaily ? "[Daily]" : "")}");
            }
        }
        private string Prompt(string text)
        {
            return Microsoft.VisualBasic.Interaction.InputBox(text, "Hestia", "");
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            LoadGames();
        }

        private void cBox_game_SelectedIndexChanged(object sender, EventArgs e)
        {
            var combo = cBox_game;

            if (combo.SelectedItem == null) return;

            var parts = combo.SelectedItem.ToString().Split(':');

            _selectedGameId = int.Parse(parts[0]);

            LoadTasks();
        }

        private void btn_addGame_Click(object sender, EventArgs e)
        {
            string name = Prompt("Game name:");

            if (string.IsNullOrWhiteSpace(name)) return;

            _service.AddGame(name);
            LoadGames();
        }

        private void btn_addTask_Click(object sender, EventArgs e)
        {
            if (_selectedGameId == -1) return;

            string name = Prompt("Task name:");

            if (string.IsNullOrWhiteSpace(name)) return;

            _service.AddTask(_selectedGameId, name);

            LoadTasks();
        }

        private void btn_completeTask_Click(object sender, EventArgs e)
        {
            var list = lbox_taskList;

            if (list.SelectedItem == null) return;

            var parts = list.SelectedItem.ToString().Split(':');

            int taskId = int.Parse(parts[0]);

            _service.MarkTaskCompleted(taskId, true);

            LoadTasks();
        }
    }
}
