namespace Hestia
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cBox_game = new ComboBox();
            btn_addGame = new Button();
            lbox_taskList = new ListBox();
            btn_addTask = new Button();
            btn_completeTask = new Button();
            SuspendLayout();
            // 
            // cBox_game
            // 
            cBox_game.FormattingEnabled = true;
            cBox_game.Location = new Point(12, 12);
            cBox_game.Name = "cBox_game";
            cBox_game.Size = new Size(299, 23);
            cBox_game.TabIndex = 0;
            cBox_game.SelectedIndexChanged += cBox_game_SelectedIndexChanged;
            // 
            // btn_addGame
            // 
            btn_addGame.Location = new Point(317, 12);
            btn_addGame.Name = "btn_addGame";
            btn_addGame.Size = new Size(75, 23);
            btn_addGame.TabIndex = 1;
            btn_addGame.Text = "Add Game";
            btn_addGame.UseVisualStyleBackColor = true;
            btn_addGame.Click += btn_addGame_Click;
            // 
            // lbox_taskList
            // 
            lbox_taskList.FormattingEnabled = true;
            lbox_taskList.Location = new Point(12, 41);
            lbox_taskList.Name = "lbox_taskList";
            lbox_taskList.Size = new Size(299, 214);
            lbox_taskList.TabIndex = 2;
            // 
            // btn_addTask
            // 
            btn_addTask.Location = new Point(317, 41);
            btn_addTask.Name = "btn_addTask";
            btn_addTask.Size = new Size(75, 23);
            btn_addTask.TabIndex = 3;
            btn_addTask.Text = "Add Task";
            btn_addTask.UseVisualStyleBackColor = true;
            btn_addTask.Click += btn_addTask_Click;
            // 
            // btn_completeTask
            // 
            btn_completeTask.Location = new Point(317, 70);
            btn_completeTask.Name = "btn_completeTask";
            btn_completeTask.Size = new Size(75, 23);
            btn_completeTask.TabIndex = 4;
            btn_completeTask.Text = "Complete";
            btn_completeTask.UseVisualStyleBackColor = true;
            btn_completeTask.Click += btn_completeTask_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(402, 266);
            Controls.Add(btn_completeTask);
            Controls.Add(btn_addTask);
            Controls.Add(lbox_taskList);
            Controls.Add(btn_addGame);
            Controls.Add(cBox_game);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            SizeGripStyle = SizeGripStyle.Hide;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hestia";
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cBox_game;
        private Button btn_addGame;
        private ListBox lbox_taskList;
        private Button btn_addTask;
        private Button btn_completeTask;
    }
}
