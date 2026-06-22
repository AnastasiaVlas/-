
namespace ООО__Книжный_клуб_
{
    partial class Glavnaiya
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStripVhod = new System.Windows.Forms.MenuStrip();
            this.входToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.регистрацияToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.labelZagolovok = new System.Windows.Forms.Label();
            this.dataGridViewSpisokTovarov = new System.Windows.Forms.DataGridView();
            this.buttonProsmotrZakaza = new System.Windows.Forms.Button();
            this.dataGridViewZakazi = new System.Windows.Forms.DataGridView();
            this.labelZacazi = new System.Windows.Forms.Label();
            this.labelSpisokTovarov = new System.Windows.Forms.Label();
            this.labelFIO = new System.Windows.Forms.Label();
            this.labelID = new System.Windows.Forms.Label();
            this.buttonDobavitTovar = new System.Windows.Forms.Button();
            this.buttonUdalitTovar = new System.Windows.Forms.Button();
            this.buttonRedactirovatTovar = new System.Windows.Forms.Button();
            this.buttonRedactirovatZacaz = new System.Windows.Forms.Button();
            this.buttonSformirovatZacaz = new System.Windows.Forms.Button();
            this.labelKodZacaza = new System.Windows.Forms.Label();
            this.labelDataZacaza = new System.Windows.Forms.Label();
            this.labelSummaZacaza = new System.Windows.Forms.Label();
            this.labelPunktVidachi = new System.Windows.Forms.Label();
            this.labelKodPolucheniya = new System.Windows.Forms.Label();
            this.labelPolzovatel = new System.Windows.Forms.Label();
            this.labelStatusZakaza = new System.Windows.Forms.Label();
            this.textBoxKodZacaza = new System.Windows.Forms.TextBox();
            this.dateTimePickerDataZacaza = new System.Windows.Forms.DateTimePicker();
            this.textBoxSummaZacaza = new System.Windows.Forms.TextBox();
            this.comboBoxPunktVidachi = new System.Windows.Forms.ComboBox();
            this.textBoxKodPolucheniya = new System.Windows.Forms.TextBox();
            this.comboBoxPolzovatel = new System.Windows.Forms.ComboBox();
            this.labelKodTovara = new System.Windows.Forms.Label();
            this.labelPoiskTovarov = new System.Windows.Forms.Label();
            this.textBoxPoiskTovarov = new System.Windows.Forms.TextBox();
            this.buttonPoiskTovarov = new System.Windows.Forms.Button();
            this.textBoxStatusZakaza = new System.Windows.Forms.TextBox();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.groupBoxZacazi = new System.Windows.Forms.GroupBox();
            this.menuStripVhod.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSpisokTovarov)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewZakazi)).BeginInit();
            this.groupBoxZacazi.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStripVhod
            // 
            this.menuStripVhod.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.входToolStripMenuItem,
            this.регистрацияToolStripMenuItem});
            this.menuStripVhod.Location = new System.Drawing.Point(0, 0);
            this.menuStripVhod.Name = "menuStripVhod";
            this.menuStripVhod.Size = new System.Drawing.Size(1341, 24);
            this.menuStripVhod.TabIndex = 0;
            this.menuStripVhod.Text = "menuStrip1";
            // 
            // входToolStripMenuItem
            // 
            this.входToolStripMenuItem.Name = "входToolStripMenuItem";
            this.входToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.входToolStripMenuItem.Text = "Вход";
            this.входToolStripMenuItem.Click += new System.EventHandler(this.входToolStripMenuItem_Click);
            // 
            // регистрацияToolStripMenuItem
            // 
            this.регистрацияToolStripMenuItem.Name = "регистрацияToolStripMenuItem";
            this.регистрацияToolStripMenuItem.Size = new System.Drawing.Size(88, 20);
            this.регистрацияToolStripMenuItem.Text = "Регистрация";
            this.регистрацияToolStripMenuItem.Click += new System.EventHandler(this.регистрацияToolStripMenuItem_Click);
            // 
            // labelZagolovok
            // 
            this.labelZagolovok.AutoSize = true;
            this.labelZagolovok.Location = new System.Drawing.Point(12, 24);
            this.labelZagolovok.Name = "labelZagolovok";
            this.labelZagolovok.Size = new System.Drawing.Size(119, 13);
            this.labelZagolovok.TabIndex = 1;
            this.labelZagolovok.Text = "ООО «Книжный клуб»";
            // 
            // dataGridViewSpisokTovarov
            // 
            this.dataGridViewSpisokTovarov.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.dataGridViewSpisokTovarov.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewSpisokTovarov.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewSpisokTovarov.Location = new System.Drawing.Point(0, 101);
            this.dataGridViewSpisokTovarov.Name = "dataGridViewSpisokTovarov";
            this.dataGridViewSpisokTovarov.Size = new System.Drawing.Size(556, 454);
            this.dataGridViewSpisokTovarov.TabIndex = 2;
            this.dataGridViewSpisokTovarov.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewSpisokTovarov_CellEnter);
            // 
            // buttonProsmotrZakaza
            // 
            this.buttonProsmotrZakaza.Location = new System.Drawing.Point(383, 76);
            this.buttonProsmotrZakaza.Name = "buttonProsmotrZakaza";
            this.buttonProsmotrZakaza.Size = new System.Drawing.Size(173, 23);
            this.buttonProsmotrZakaza.TabIndex = 4;
            this.buttonProsmotrZakaza.Text = "Просмотреть состав заказа";
            this.buttonProsmotrZakaza.UseVisualStyleBackColor = true;
            this.buttonProsmotrZakaza.Visible = false;
            // 
            // dataGridViewZakazi
            // 
            this.dataGridViewZakazi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.dataGridViewZakazi.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewZakazi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewZakazi.Location = new System.Drawing.Point(560, 267);
            this.dataGridViewZakazi.Name = "dataGridViewZakazi";
            this.dataGridViewZakazi.Size = new System.Drawing.Size(240, 288);
            this.dataGridViewZakazi.TabIndex = 5;
            this.dataGridViewZakazi.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewZakazi_CellEnter);
            // 
            // labelZacazi
            // 
            this.labelZacazi.AutoSize = true;
            this.labelZacazi.Location = new System.Drawing.Point(562, 251);
            this.labelZacazi.Name = "labelZacazi";
            this.labelZacazi.Size = new System.Drawing.Size(46, 13);
            this.labelZacazi.TabIndex = 6;
            this.labelZacazi.Text = "Заказы";
            // 
            // labelSpisokTovarov
            // 
            this.labelSpisokTovarov.AutoSize = true;
            this.labelSpisokTovarov.Location = new System.Drawing.Point(12, 82);
            this.labelSpisokTovarov.Name = "labelSpisokTovarov";
            this.labelSpisokTovarov.Size = new System.Drawing.Size(88, 13);
            this.labelSpisokTovarov.TabIndex = 7;
            this.labelSpisokTovarov.Text = "Список товаров";
            // 
            // labelFIO
            // 
            this.labelFIO.AutoSize = true;
            this.labelFIO.Location = new System.Drawing.Point(232, 24);
            this.labelFIO.Name = "labelFIO";
            this.labelFIO.Size = new System.Drawing.Size(34, 13);
            this.labelFIO.TabIndex = 8;
            this.labelFIO.Text = "ФИО";
            this.labelFIO.Visible = false;
            // 
            // labelID
            // 
            this.labelID.AutoSize = true;
            this.labelID.Location = new System.Drawing.Point(770, 24);
            this.labelID.Name = "labelID";
            this.labelID.Size = new System.Drawing.Size(18, 13);
            this.labelID.TabIndex = 9;
            this.labelID.Text = "ID";
            this.labelID.Visible = false;
            // 
            // buttonDobavitTovar
            // 
            this.buttonDobavitTovar.Location = new System.Drawing.Point(562, 72);
            this.buttonDobavitTovar.Name = "buttonDobavitTovar";
            this.buttonDobavitTovar.Size = new System.Drawing.Size(173, 23);
            this.buttonDobavitTovar.TabIndex = 10;
            this.buttonDobavitTovar.Text = "Добавить товар";
            this.buttonDobavitTovar.UseVisualStyleBackColor = true;
            this.buttonDobavitTovar.Visible = false;
            this.buttonDobavitTovar.Click += new System.EventHandler(this.buttonDobavitTovar_Click);
            // 
            // buttonUdalitTovar
            // 
            this.buttonUdalitTovar.Location = new System.Drawing.Point(565, 101);
            this.buttonUdalitTovar.Name = "buttonUdalitTovar";
            this.buttonUdalitTovar.Size = new System.Drawing.Size(173, 23);
            this.buttonUdalitTovar.TabIndex = 11;
            this.buttonUdalitTovar.Text = "Удалить товар";
            this.buttonUdalitTovar.UseVisualStyleBackColor = true;
            this.buttonUdalitTovar.Visible = false;
            this.buttonUdalitTovar.Click += new System.EventHandler(this.buttonUdalitTovar_Click);
            // 
            // buttonRedactirovatTovar
            // 
            this.buttonRedactirovatTovar.Location = new System.Drawing.Point(565, 130);
            this.buttonRedactirovatTovar.Name = "buttonRedactirovatTovar";
            this.buttonRedactirovatTovar.Size = new System.Drawing.Size(173, 23);
            this.buttonRedactirovatTovar.TabIndex = 12;
            this.buttonRedactirovatTovar.Text = "Редактировать товар";
            this.buttonRedactirovatTovar.UseVisualStyleBackColor = true;
            this.buttonRedactirovatTovar.Visible = false;
            this.buttonRedactirovatTovar.Click += new System.EventHandler(this.buttonRedactirovatTovar_Click);
            // 
            // buttonRedactirovatZacaz
            // 
            this.buttonRedactirovatZacaz.Location = new System.Drawing.Point(28, 221);
            this.buttonRedactirovatZacaz.Name = "buttonRedactirovatZacaz";
            this.buttonRedactirovatZacaz.Size = new System.Drawing.Size(314, 23);
            this.buttonRedactirovatZacaz.TabIndex = 13;
            this.buttonRedactirovatZacaz.Text = "Редактировать заказ";
            this.buttonRedactirovatZacaz.UseVisualStyleBackColor = true;
            this.buttonRedactirovatZacaz.Click += new System.EventHandler(this.buttonRedactirovatZacaz_Click);
            // 
            // buttonSformirovatZacaz
            // 
            this.buttonSformirovatZacaz.Location = new System.Drawing.Point(204, 76);
            this.buttonSformirovatZacaz.Name = "buttonSformirovatZacaz";
            this.buttonSformirovatZacaz.Size = new System.Drawing.Size(173, 23);
            this.buttonSformirovatZacaz.TabIndex = 14;
            this.buttonSformirovatZacaz.Text = "Сформировать  заказ";
            this.buttonSformirovatZacaz.UseVisualStyleBackColor = true;
            this.buttonSformirovatZacaz.Visible = false;
            // 
            // labelKodZacaza
            // 
            this.labelKodZacaza.AutoSize = true;
            this.labelKodZacaza.Enabled = false;
            this.labelKodZacaza.Location = new System.Drawing.Point(25, 32);
            this.labelKodZacaza.Name = "labelKodZacaza";
            this.labelKodZacaza.Size = new System.Drawing.Size(65, 13);
            this.labelKodZacaza.TabIndex = 15;
            this.labelKodZacaza.Text = "Код заказа";
            // 
            // labelDataZacaza
            // 
            this.labelDataZacaza.AutoSize = true;
            this.labelDataZacaza.Location = new System.Drawing.Point(25, 57);
            this.labelDataZacaza.Name = "labelDataZacaza";
            this.labelDataZacaza.Size = new System.Drawing.Size(72, 13);
            this.labelDataZacaza.TabIndex = 16;
            this.labelDataZacaza.Text = "Дата заказа";
            // 
            // labelSummaZacaza
            // 
            this.labelSummaZacaza.AutoSize = true;
            this.labelSummaZacaza.Location = new System.Drawing.Point(25, 85);
            this.labelSummaZacaza.Name = "labelSummaZacaza";
            this.labelSummaZacaza.Size = new System.Drawing.Size(80, 13);
            this.labelSummaZacaza.TabIndex = 17;
            this.labelSummaZacaza.Text = "Сумма заказа";
            // 
            // labelPunktVidachi
            // 
            this.labelPunktVidachi.AutoSize = true;
            this.labelPunktVidachi.Location = new System.Drawing.Point(25, 114);
            this.labelPunktVidachi.Name = "labelPunktVidachi";
            this.labelPunktVidachi.Size = new System.Drawing.Size(77, 13);
            this.labelPunktVidachi.TabIndex = 18;
            this.labelPunktVidachi.Text = "Пункт выдачи";
            // 
            // labelKodPolucheniya
            // 
            this.labelKodPolucheniya.AutoSize = true;
            this.labelKodPolucheniya.Location = new System.Drawing.Point(24, 145);
            this.labelKodPolucheniya.Name = "labelKodPolucheniya";
            this.labelKodPolucheniya.Size = new System.Drawing.Size(81, 13);
            this.labelKodPolucheniya.TabIndex = 19;
            this.labelKodPolucheniya.Text = "Код получения";
            // 
            // labelPolzovatel
            // 
            this.labelPolzovatel.AutoSize = true;
            this.labelPolzovatel.Location = new System.Drawing.Point(24, 171);
            this.labelPolzovatel.Name = "labelPolzovatel";
            this.labelPolzovatel.Size = new System.Drawing.Size(80, 13);
            this.labelPolzovatel.TabIndex = 20;
            this.labelPolzovatel.Text = "Пользователь";
            // 
            // labelStatusZakaza
            // 
            this.labelStatusZakaza.AutoSize = true;
            this.labelStatusZakaza.Location = new System.Drawing.Point(25, 198);
            this.labelStatusZakaza.Name = "labelStatusZakaza";
            this.labelStatusZakaza.Size = new System.Drawing.Size(80, 13);
            this.labelStatusZakaza.TabIndex = 21;
            this.labelStatusZakaza.Text = "Статус заказа";
            // 
            // textBoxKodZacaza
            // 
            this.textBoxKodZacaza.Enabled = false;
            this.textBoxKodZacaza.Location = new System.Drawing.Point(116, 29);
            this.textBoxKodZacaza.Name = "textBoxKodZacaza";
            this.textBoxKodZacaza.Size = new System.Drawing.Size(226, 20);
            this.textBoxKodZacaza.TabIndex = 22;
            // 
            // dateTimePickerDataZacaza
            // 
            this.dateTimePickerDataZacaza.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePickerDataZacaza.Location = new System.Drawing.Point(116, 54);
            this.dateTimePickerDataZacaza.Name = "dateTimePickerDataZacaza";
            this.dateTimePickerDataZacaza.Size = new System.Drawing.Size(226, 20);
            this.dateTimePickerDataZacaza.TabIndex = 23;
            // 
            // textBoxSummaZacaza
            // 
            this.textBoxSummaZacaza.Location = new System.Drawing.Point(116, 84);
            this.textBoxSummaZacaza.Name = "textBoxSummaZacaza";
            this.textBoxSummaZacaza.Size = new System.Drawing.Size(226, 20);
            this.textBoxSummaZacaza.TabIndex = 24;
            // 
            // comboBoxPunktVidachi
            // 
            this.comboBoxPunktVidachi.FormattingEnabled = true;
            this.comboBoxPunktVidachi.Location = new System.Drawing.Point(116, 111);
            this.comboBoxPunktVidachi.Name = "comboBoxPunktVidachi";
            this.comboBoxPunktVidachi.Size = new System.Drawing.Size(226, 21);
            this.comboBoxPunktVidachi.TabIndex = 25;
            this.comboBoxPunktVidachi.SelectedIndexChanged += new System.EventHandler(this.comboBoxPunktVidachi_SelectedIndexChanged);
            // 
            // textBoxKodPolucheniya
            // 
            this.textBoxKodPolucheniya.Location = new System.Drawing.Point(116, 142);
            this.textBoxKodPolucheniya.Name = "textBoxKodPolucheniya";
            this.textBoxKodPolucheniya.Size = new System.Drawing.Size(226, 20);
            this.textBoxKodPolucheniya.TabIndex = 26;
            // 
            // comboBoxPolzovatel
            // 
            this.comboBoxPolzovatel.FormattingEnabled = true;
            this.comboBoxPolzovatel.Location = new System.Drawing.Point(116, 168);
            this.comboBoxPolzovatel.Name = "comboBoxPolzovatel";
            this.comboBoxPolzovatel.Size = new System.Drawing.Size(226, 21);
            this.comboBoxPolzovatel.TabIndex = 27;
            this.comboBoxPolzovatel.SelectedIndexChanged += new System.EventHandler(this.comboBoxPolzovatel_SelectedIndexChanged);
            // 
            // labelKodTovara
            // 
            this.labelKodTovara.AutoSize = true;
            this.labelKodTovara.Location = new System.Drawing.Point(562, 182);
            this.labelKodTovara.Name = "labelKodTovara";
            this.labelKodTovara.Size = new System.Drawing.Size(60, 13);
            this.labelKodTovara.TabIndex = 29;
            this.labelKodTovara.Text = "KodTovara";
            this.labelKodTovara.Visible = false;
            // 
            // labelPoiskTovarov
            // 
            this.labelPoiskTovarov.AutoSize = true;
            this.labelPoiskTovarov.Location = new System.Drawing.Point(12, 53);
            this.labelPoiskTovarov.Name = "labelPoiskTovarov";
            this.labelPoiskTovarov.Size = new System.Drawing.Size(83, 13);
            this.labelPoiskTovarov.TabIndex = 30;
            this.labelPoiskTovarov.Text = "Поиск товаров";
            // 
            // textBoxPoiskTovarov
            // 
            this.textBoxPoiskTovarov.Location = new System.Drawing.Point(101, 50);
            this.textBoxPoiskTovarov.Name = "textBoxPoiskTovarov";
            this.textBoxPoiskTovarov.Size = new System.Drawing.Size(226, 20);
            this.textBoxPoiskTovarov.TabIndex = 31;
            // 
            // buttonPoiskTovarov
            // 
            this.buttonPoiskTovarov.Location = new System.Drawing.Point(333, 48);
            this.buttonPoiskTovarov.Name = "buttonPoiskTovarov";
            this.buttonPoiskTovarov.Size = new System.Drawing.Size(62, 23);
            this.buttonPoiskTovarov.TabIndex = 32;
            this.buttonPoiskTovarov.Text = "поиск";
            this.buttonPoiskTovarov.UseVisualStyleBackColor = true;
            this.buttonPoiskTovarov.Click += new System.EventHandler(this.buttonPoiskTovarov_Click);
            // 
            // textBoxStatusZakaza
            // 
            this.textBoxStatusZakaza.Location = new System.Drawing.Point(116, 195);
            this.textBoxStatusZakaza.Name = "textBoxStatusZakaza";
            this.textBoxStatusZakaza.Size = new System.Drawing.Size(226, 20);
            this.textBoxStatusZakaza.TabIndex = 28;
            // 
            // groupBoxZacazi
            // 
            this.groupBoxZacazi.Controls.Add(this.textBoxKodZacaza);
            this.groupBoxZacazi.Controls.Add(this.buttonRedactirovatZacaz);
            this.groupBoxZacazi.Controls.Add(this.labelKodZacaza);
            this.groupBoxZacazi.Controls.Add(this.labelDataZacaza);
            this.groupBoxZacazi.Controls.Add(this.labelSummaZacaza);
            this.groupBoxZacazi.Controls.Add(this.textBoxStatusZakaza);
            this.groupBoxZacazi.Controls.Add(this.labelPunktVidachi);
            this.groupBoxZacazi.Controls.Add(this.comboBoxPolzovatel);
            this.groupBoxZacazi.Controls.Add(this.labelKodPolucheniya);
            this.groupBoxZacazi.Controls.Add(this.textBoxKodPolucheniya);
            this.groupBoxZacazi.Controls.Add(this.labelPolzovatel);
            this.groupBoxZacazi.Controls.Add(this.comboBoxPunktVidachi);
            this.groupBoxZacazi.Controls.Add(this.labelStatusZakaza);
            this.groupBoxZacazi.Controls.Add(this.textBoxSummaZacaza);
            this.groupBoxZacazi.Controls.Add(this.dateTimePickerDataZacaza);
            this.groupBoxZacazi.Location = new System.Drawing.Point(826, 279);
            this.groupBoxZacazi.Name = "groupBoxZacazi";
            this.groupBoxZacazi.Size = new System.Drawing.Size(370, 262);
            this.groupBoxZacazi.TabIndex = 33;
            this.groupBoxZacazi.TabStop = false;
            this.groupBoxZacazi.Text = "Редактирование заказов";
            this.groupBoxZacazi.Visible = false;
            // 
            // Glavnaiya
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1341, 553);
            this.Controls.Add(this.groupBoxZacazi);
            this.Controls.Add(this.buttonPoiskTovarov);
            this.Controls.Add(this.textBoxPoiskTovarov);
            this.Controls.Add(this.labelPoiskTovarov);
            this.Controls.Add(this.labelKodTovara);
            this.Controls.Add(this.buttonSformirovatZacaz);
            this.Controls.Add(this.buttonRedactirovatTovar);
            this.Controls.Add(this.buttonUdalitTovar);
            this.Controls.Add(this.buttonDobavitTovar);
            this.Controls.Add(this.labelID);
            this.Controls.Add(this.labelFIO);
            this.Controls.Add(this.labelSpisokTovarov);
            this.Controls.Add(this.labelZacazi);
            this.Controls.Add(this.dataGridViewZakazi);
            this.Controls.Add(this.buttonProsmotrZakaza);
            this.Controls.Add(this.dataGridViewSpisokTovarov);
            this.Controls.Add(this.labelZagolovok);
            this.Controls.Add(this.menuStripVhod);
            this.MinimumSize = new System.Drawing.Size(900, 500);
            this.Name = "Glavnaiya";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Книжный магазин";
            this.Load += new System.EventHandler(this.Glavnaiya_Load);
            this.menuStripVhod.ResumeLayout(false);
            this.menuStripVhod.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSpisokTovarov)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewZakazi)).EndInit();
            this.groupBoxZacazi.ResumeLayout(false);
            this.groupBoxZacazi.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStripVhod;
        private System.Windows.Forms.ToolStripMenuItem входToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem регистрацияToolStripMenuItem;
        private System.Windows.Forms.Label labelZagolovok;
        private System.Windows.Forms.DataGridView dataGridViewSpisokTovarov;
        private System.Windows.Forms.DataGridView dataGridViewZakazi;
        private System.Windows.Forms.Label labelZacazi;
        private System.Windows.Forms.Label labelSpisokTovarov;
        public System.Windows.Forms.Label labelFIO;
        public System.Windows.Forms.Label labelID;
        public System.Windows.Forms.Button buttonRedactirovatZacaz;
        public System.Windows.Forms.Button buttonSformirovatZacaz;
        public System.Windows.Forms.Button buttonDobavitTovar;
        public System.Windows.Forms.Button buttonUdalitTovar;
        public System.Windows.Forms.Button buttonRedactirovatTovar;
        private System.Windows.Forms.Label labelKodZacaza;
        private System.Windows.Forms.Label labelDataZacaza;
        private System.Windows.Forms.Label labelSummaZacaza;
        private System.Windows.Forms.Label labelPunktVidachi;
        private System.Windows.Forms.Label labelKodPolucheniya;
        private System.Windows.Forms.Label labelPolzovatel;
        private System.Windows.Forms.Label labelStatusZakaza;
        private System.Windows.Forms.TextBox textBoxKodZacaza;
        private System.Windows.Forms.DateTimePicker dateTimePickerDataZacaza;
        private System.Windows.Forms.TextBox textBoxSummaZacaza;
        private System.Windows.Forms.ComboBox comboBoxPunktVidachi;
        private System.Windows.Forms.TextBox textBoxKodPolucheniya;
        private System.Windows.Forms.ComboBox comboBoxPolzovatel;
        public System.Windows.Forms.Label labelKodTovara;
        private System.Windows.Forms.Label labelPoiskTovarov;
        private System.Windows.Forms.TextBox textBoxPoiskTovarov;
        public System.Windows.Forms.Button buttonPoiskTovarov;
        private System.Windows.Forms.TextBox textBoxStatusZakaza;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        public System.Windows.Forms.GroupBox groupBoxZacazi;
        public System.Windows.Forms.Button buttonProsmotrZakaza;
    }
}

