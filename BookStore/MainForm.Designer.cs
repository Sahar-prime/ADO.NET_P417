namespace BookStore
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabCatalog;
        private System.Windows.Forms.TabPage tabPromos;
        private System.Windows.Forms.TabPage tabReservations;
        private System.Windows.Forms.TabPage tabAnalytics;

        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.Label lblT;
        private System.Windows.Forms.Label lblA;
        private System.Windows.Forms.Label lblP;
        private System.Windows.Forms.Label lblG;
        private System.Windows.Forms.Label lblPgYr;
        private System.Windows.Forms.Label lblPrices;
        private System.Windows.Forms.Label lblSt;
        private System.Windows.Forms.Label lblOp;
        private System.Windows.Forms.TextBox txtSearchTitle;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.TextBox txtAuthor;
        private System.Windows.Forms.TextBox txtPublisher;
        private System.Windows.Forms.TextBox txtGenre;
        private System.Windows.Forms.TextBox txtReason;
        private System.Windows.Forms.ComboBox cmbFilterAuthor;
        private System.Windows.Forms.ComboBox cmbFilterGenre;
        private System.Windows.Forms.ComboBox cmbPrevBook;
        private System.Windows.Forms.NumericUpDown numPages;
        private System.Windows.Forms.NumericUpDown numYear;
        private System.Windows.Forms.NumericUpDown numCostPrice;
        private System.Windows.Forms.NumericUpDown numSellPrice;
        private System.Windows.Forms.NumericUpDown numStock;
        private System.Windows.Forms.NumericUpDown numOpQty;
        private System.Windows.Forms.CheckBox chkIsSequel;
        private System.Windows.Forms.DataGridView dgvBooks;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnResetSearch;
        private System.Windows.Forms.Button btnAddBook;
        private System.Windows.Forms.Button btnUpdateBook;
        private System.Windows.Forms.Button btnDeleteBook;
        private System.Windows.Forms.Button btnSellBook;
        private System.Windows.Forms.Button btnWriteOffBook;

        private System.Windows.Forms.Label lblPromo;
        private System.Windows.Forms.TextBox txtPromoTitle;
        private System.Windows.Forms.NumericUpDown numPromoDiscount;
        private System.Windows.Forms.DateTimePicker dtpPromoStart;
        private System.Windows.Forms.DateTimePicker dtpPromoEnd;
        private System.Windows.Forms.ComboBox cmbPromos;
        private System.Windows.Forms.Button btnCreatePromo;
        private System.Windows.Forms.Button btnApplyPromo;
        private System.Windows.Forms.Button btnRemovePromo;
        private System.Windows.Forms.DataGridView dgvPromoBooks;

        private System.Windows.Forms.Label lblRes;
        private System.Windows.Forms.TextBox txtCustName;
        private System.Windows.Forms.TextBox txtCustPhone;
        private System.Windows.Forms.NumericUpDown numResQty;
        private System.Windows.Forms.Button btnReserveBook;
        private System.Windows.Forms.Button btnCompleteRes;
        private System.Windows.Forms.Button btnCancelRes;
        private System.Windows.Forms.DataGridView dgvReservations;

        private System.Windows.Forms.RadioButton rbDay;
        private System.Windows.Forms.RadioButton rbWeek;
        private System.Windows.Forms.RadioButton rbMonth;
        private System.Windows.Forms.RadioButton rbYear;
        private System.Windows.Forms.Button btnRepNew;
        private System.Windows.Forms.Button btnRepTopBooks;
        private System.Windows.Forms.Button btnRepTopAuthors;
        private System.Windows.Forms.Button btnRepTopGenres;
        private System.Windows.Forms.DataGridView dgvAnalytics;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabCatalog = new System.Windows.Forms.TabPage();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearchTitle = new System.Windows.Forms.TextBox();
            this.cmbFilterAuthor = new System.Windows.Forms.ComboBox();
            this.cmbFilterGenre = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnResetSearch = new System.Windows.Forms.Button();
            this.dgvBooks = new System.Windows.Forms.DataGridView();
            this.lblT = new System.Windows.Forms.Label();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.lblA = new System.Windows.Forms.Label();
            this.txtAuthor = new System.Windows.Forms.TextBox();
            this.lblP = new System.Windows.Forms.Label();
            this.txtPublisher = new System.Windows.Forms.TextBox();
            this.lblG = new System.Windows.Forms.Label();
            this.txtGenre = new System.Windows.Forms.TextBox();
            this.lblPgYr = new System.Windows.Forms.Label();
            this.numPages = new System.Windows.Forms.NumericUpDown();
            this.numYear = new System.Windows.Forms.NumericUpDown();
            this.lblPrices = new System.Windows.Forms.Label();
            this.numCostPrice = new System.Windows.Forms.NumericUpDown();
            this.numSellPrice = new System.Windows.Forms.NumericUpDown();
            this.lblSt = new System.Windows.Forms.Label();
            this.numStock = new System.Windows.Forms.NumericUpDown();
            this.chkIsSequel = new System.Windows.Forms.CheckBox();
            this.cmbPrevBook = new System.Windows.Forms.ComboBox();
            this.btnAddBook = new System.Windows.Forms.Button();
            this.btnUpdateBook = new System.Windows.Forms.Button();
            this.btnDeleteBook = new System.Windows.Forms.Button();
            this.lblOp = new System.Windows.Forms.Label();
            this.numOpQty = new System.Windows.Forms.NumericUpDown();
            this.txtReason = new System.Windows.Forms.TextBox();
            this.btnSellBook = new System.Windows.Forms.Button();
            this.btnWriteOffBook = new System.Windows.Forms.Button();
            this.tabPromos = new System.Windows.Forms.TabPage();
            this.lblPromo = new System.Windows.Forms.Label();
            this.txtPromoTitle = new System.Windows.Forms.TextBox();
            this.numPromoDiscount = new System.Windows.Forms.NumericUpDown();
            this.dtpPromoStart = new System.Windows.Forms.DateTimePicker();
            this.dtpPromoEnd = new System.Windows.Forms.DateTimePicker();
            this.btnCreatePromo = new System.Windows.Forms.Button();
            this.cmbPromos = new System.Windows.Forms.ComboBox();
            this.btnApplyPromo = new System.Windows.Forms.Button();
            this.btnRemovePromo = new System.Windows.Forms.Button();
            this.dgvPromoBooks = new System.Windows.Forms.DataGridView();
            this.tabReservations = new System.Windows.Forms.TabPage();
            this.lblRes = new System.Windows.Forms.Label();
            this.txtCustName = new System.Windows.Forms.TextBox();
            this.txtCustPhone = new System.Windows.Forms.TextBox();
            this.numResQty = new System.Windows.Forms.NumericUpDown();
            this.btnReserveBook = new System.Windows.Forms.Button();
            this.btnCompleteRes = new System.Windows.Forms.Button();
            this.btnCancelRes = new System.Windows.Forms.Button();
            this.dgvReservations = new System.Windows.Forms.DataGridView();
            this.tabAnalytics = new System.Windows.Forms.TabPage();
            this.rbDay = new System.Windows.Forms.RadioButton();
            this.rbWeek = new System.Windows.Forms.RadioButton();
            this.rbMonth = new System.Windows.Forms.RadioButton();
            this.rbYear = new System.Windows.Forms.RadioButton();
            this.btnRepNew = new System.Windows.Forms.Button();
            this.btnRepTopBooks = new System.Windows.Forms.Button();
            this.btnRepTopAuthors = new System.Windows.Forms.Button();
            this.btnRepTopGenres = new System.Windows.Forms.Button();
            this.dgvAnalytics = new System.Windows.Forms.DataGridView();
            this.tabControl.SuspendLayout();
            this.tabCatalog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPages)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCostPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSellPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numOpQty)).BeginInit();
            this.tabPromos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPromoDiscount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPromoBooks)).BeginInit();
            this.tabReservations.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numResQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReservations)).BeginInit();
            this.tabAnalytics.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAnalytics)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabCatalog);
            this.tabControl.Controls.Add(this.tabPromos);
            this.tabControl.Controls.Add(this.tabReservations);
            this.tabControl.Controls.Add(this.tabAnalytics);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1024, 575);
            this.tabControl.TabIndex = 0;
            // 
            // tabCatalog
            // 
            this.tabCatalog.Controls.Add(this.lblSearch);
            this.tabCatalog.Controls.Add(this.txtSearchTitle);
            this.tabCatalog.Controls.Add(this.cmbFilterAuthor);
            this.tabCatalog.Controls.Add(this.cmbFilterGenre);
            this.tabCatalog.Controls.Add(this.btnSearch);
            this.tabCatalog.Controls.Add(this.btnResetSearch);
            this.tabCatalog.Controls.Add(this.dgvBooks);
            this.tabCatalog.Controls.Add(this.lblT);
            this.tabCatalog.Controls.Add(this.txtTitle);
            this.tabCatalog.Controls.Add(this.lblA);
            this.tabCatalog.Controls.Add(this.txtAuthor);
            this.tabCatalog.Controls.Add(this.lblP);
            this.tabCatalog.Controls.Add(this.txtPublisher);
            this.tabCatalog.Controls.Add(this.lblG);
            this.tabCatalog.Controls.Add(this.txtGenre);
            this.tabCatalog.Controls.Add(this.lblPgYr);
            this.tabCatalog.Controls.Add(this.numPages);
            this.tabCatalog.Controls.Add(this.numYear);
            this.tabCatalog.Controls.Add(this.lblPrices);
            this.tabCatalog.Controls.Add(this.numCostPrice);
            this.tabCatalog.Controls.Add(this.numSellPrice);
            this.tabCatalog.Controls.Add(this.lblSt);
            this.tabCatalog.Controls.Add(this.numStock);
            this.tabCatalog.Controls.Add(this.chkIsSequel);
            this.tabCatalog.Controls.Add(this.cmbPrevBook);
            this.tabCatalog.Controls.Add(this.btnAddBook);
            this.tabCatalog.Controls.Add(this.btnUpdateBook);
            this.tabCatalog.Controls.Add(this.btnDeleteBook);
            this.tabCatalog.Controls.Add(this.lblOp);
            this.tabCatalog.Controls.Add(this.numOpQty);
            this.tabCatalog.Controls.Add(this.txtReason);
            this.tabCatalog.Controls.Add(this.btnSellBook);
            this.tabCatalog.Controls.Add(this.btnWriteOffBook);
            this.tabCatalog.Location = new System.Drawing.Point(4, 22);
            this.tabCatalog.Name = "tabCatalog";
            this.tabCatalog.Size = new System.Drawing.Size(1016, 549);
            this.tabCatalog.TabIndex = 0;
            this.tabCatalog.Text = "Каталог и операции";
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(16, 18);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(110, 13);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "Поиск по названию:";
            // 
            // txtSearchTitle
            // 
            this.txtSearchTitle.Location = new System.Drawing.Point(19, 34);
            this.txtSearchTitle.Name = "txtSearchTitle";
            this.txtSearchTitle.Size = new System.Drawing.Size(180, 20);
            this.txtSearchTitle.TabIndex = 1;
            // 
            // cmbFilterAuthor
            // 
            this.cmbFilterAuthor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterAuthor.Location = new System.Drawing.Point(205, 33);
            this.cmbFilterAuthor.Name = "cmbFilterAuthor";
            this.cmbFilterAuthor.Size = new System.Drawing.Size(160, 21);
            this.cmbFilterAuthor.TabIndex = 2;
            // 
            // cmbFilterGenre
            // 
            this.cmbFilterGenre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterGenre.Location = new System.Drawing.Point(371, 33);
            this.cmbFilterGenre.Name = "cmbFilterGenre";
            this.cmbFilterGenre.Size = new System.Drawing.Size(150, 21);
            this.cmbFilterGenre.TabIndex = 3;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(527, 31);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(80, 23);
            this.btnSearch.TabIndex = 4;
            this.btnSearch.Text = "Найти";
            this.btnSearch.Click += new System.EventHandler(this.BtnSearch_Click);
            // 
            // btnResetSearch
            // 
            this.btnResetSearch.Location = new System.Drawing.Point(613, 31);
            this.btnResetSearch.Name = "btnResetSearch";
            this.btnResetSearch.Size = new System.Drawing.Size(80, 23);
            this.btnResetSearch.TabIndex = 5;
            this.btnResetSearch.Text = "Сброс";
            this.btnResetSearch.Click += new System.EventHandler(this.BtnResetSearch_Click);
            // 
            // dgvBooks
            // 
            this.dgvBooks.AllowUserToAddRows = false;
            this.dgvBooks.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBooks.Location = new System.Drawing.Point(15, 60);
            this.dgvBooks.Name = "dgvBooks";
            this.dgvBooks.ReadOnly = true;
            this.dgvBooks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBooks.Size = new System.Drawing.Size(700, 470);
            this.dgvBooks.TabIndex = 6;
            this.dgvBooks.SelectionChanged += new System.EventHandler(this.DgvBooks_SelectionChanged);
            // 
            // lblT
            // 
            this.lblT.AutoSize = true;
            this.lblT.Location = new System.Drawing.Point(730, 28);
            this.lblT.Name = "lblT";
            this.lblT.Size = new System.Drawing.Size(60, 13);
            this.lblT.TabIndex = 7;
            this.lblT.Text = "Название:";
            // 
            // txtTitle
            // 
            this.txtTitle.Location = new System.Drawing.Point(825, 25);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(180, 20);
            this.txtTitle.TabIndex = 8;
            // 
            // lblA
            // 
            this.lblA.AutoSize = true;
            this.lblA.Location = new System.Drawing.Point(730, 58);
            this.lblA.Name = "lblA";
            this.lblA.Size = new System.Drawing.Size(40, 13);
            this.lblA.TabIndex = 9;
            this.lblA.Text = "Автор:";
            // 
            // txtAuthor
            // 
            this.txtAuthor.Location = new System.Drawing.Point(825, 55);
            this.txtAuthor.Name = "txtAuthor";
            this.txtAuthor.Size = new System.Drawing.Size(180, 20);
            this.txtAuthor.TabIndex = 10;
            // 
            // lblP
            // 
            this.lblP.AutoSize = true;
            this.lblP.Location = new System.Drawing.Point(730, 88);
            this.lblP.Name = "lblP";
            this.lblP.Size = new System.Drawing.Size(56, 13);
            this.lblP.TabIndex = 11;
            this.lblP.Text = "Издат-во:";
            // 
            // txtPublisher
            // 
            this.txtPublisher.Location = new System.Drawing.Point(825, 85);
            this.txtPublisher.Name = "txtPublisher";
            this.txtPublisher.Size = new System.Drawing.Size(180, 20);
            this.txtPublisher.TabIndex = 12;
            // 
            // lblG
            // 
            this.lblG.AutoSize = true;
            this.lblG.Location = new System.Drawing.Point(730, 118);
            this.lblG.Name = "lblG";
            this.lblG.Size = new System.Drawing.Size(39, 13);
            this.lblG.TabIndex = 13;
            this.lblG.Text = "Жанр:";
            // 
            // txtGenre
            // 
            this.txtGenre.Location = new System.Drawing.Point(825, 115);
            this.txtGenre.Name = "txtGenre";
            this.txtGenre.Size = new System.Drawing.Size(180, 20);
            this.txtGenre.TabIndex = 14;
            // 
            // lblPgYr
            // 
            this.lblPgYr.AutoSize = true;
            this.lblPgYr.Location = new System.Drawing.Point(730, 148);
            this.lblPgYr.Name = "lblPgYr";
            this.lblPgYr.Size = new System.Drawing.Size(60, 13);
            this.lblPgYr.TabIndex = 15;
            this.lblPgYr.Text = "Стр. / Год:";
            // 
            // numPages
            // 
            this.numPages.Location = new System.Drawing.Point(825, 145);
            this.numPages.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numPages.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numPages.Name = "numPages";
            this.numPages.Size = new System.Drawing.Size(85, 20);
            this.numPages.TabIndex = 16;
            this.numPages.Value = new decimal(new int[] {
            200,
            0,
            0,
            0});
            // 
            // numYear
            // 
            this.numYear.Location = new System.Drawing.Point(920, 145);
            this.numYear.Maximum = new decimal(new int[] {
            2100,
            0,
            0,
            0});
            this.numYear.Minimum = new decimal(new int[] {
            1800,
            0,
            0,
            0});
            this.numYear.Name = "numYear";
            this.numYear.Size = new System.Drawing.Size(85, 20);
            this.numYear.TabIndex = 17;
            this.numYear.Value = new decimal(new int[] {
            2025,
            0,
            0,
            0});
            // 
            // lblPrices
            // 
            this.lblPrices.AutoSize = true;
            this.lblPrices.Location = new System.Drawing.Point(730, 178);
            this.lblPrices.Name = "lblPrices";
            this.lblPrices.Size = new System.Drawing.Size(80, 13);
            this.lblPrices.TabIndex = 18;
            this.lblPrices.Text = "Себест./Цена:";
            // 
            // numCostPrice
            // 
            this.numCostPrice.DecimalPlaces = 2;
            this.numCostPrice.Location = new System.Drawing.Point(825, 175);
            this.numCostPrice.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numCostPrice.Name = "numCostPrice";
            this.numCostPrice.Size = new System.Drawing.Size(85, 20);
            this.numCostPrice.TabIndex = 19;
            this.numCostPrice.Value = new decimal(new int[] {
            300,
            0,
            0,
            0});
            // 
            // numSellPrice
            // 
            this.numSellPrice.DecimalPlaces = 2;
            this.numSellPrice.Location = new System.Drawing.Point(920, 175);
            this.numSellPrice.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numSellPrice.Name = "numSellPrice";
            this.numSellPrice.Size = new System.Drawing.Size(85, 20);
            this.numSellPrice.TabIndex = 20;
            this.numSellPrice.Value = new decimal(new int[] {
            550,
            0,
            0,
            0});
            // 
            // lblSt
            // 
            this.lblSt.AutoSize = true;
            this.lblSt.Location = new System.Drawing.Point(730, 208);
            this.lblSt.Name = "lblSt";
            this.lblSt.Size = new System.Drawing.Size(52, 13);
            this.lblSt.TabIndex = 21;
            this.lblSt.Text = "Остаток:";
            // 
            // numStock
            // 
            this.numStock.Location = new System.Drawing.Point(825, 205);
            this.numStock.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numStock.Name = "numStock";
            this.numStock.Size = new System.Drawing.Size(85, 20);
            this.numStock.TabIndex = 22;
            this.numStock.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // chkIsSequel
            // 
            this.chkIsSequel.Location = new System.Drawing.Point(730, 235);
            this.chkIsSequel.Name = "chkIsSequel";
            this.chkIsSequel.Size = new System.Drawing.Size(270, 24);
            this.chkIsSequel.TabIndex = 23;
            this.chkIsSequel.Text = "Является продолжением книги:";
            this.chkIsSequel.CheckedChanged += new System.EventHandler(this.ChkIsSequel_CheckedChanged);
            // 
            // cmbPrevBook
            // 
            this.cmbPrevBook.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPrevBook.Enabled = false;
            this.cmbPrevBook.Location = new System.Drawing.Point(730, 260);
            this.cmbPrevBook.Name = "cmbPrevBook";
            this.cmbPrevBook.Size = new System.Drawing.Size(275, 21);
            this.cmbPrevBook.TabIndex = 24;
            // 
            // btnAddBook
            // 
            this.btnAddBook.Location = new System.Drawing.Point(730, 295);
            this.btnAddBook.Name = "btnAddBook";
            this.btnAddBook.Size = new System.Drawing.Size(132, 23);
            this.btnAddBook.TabIndex = 25;
            this.btnAddBook.Text = "Добавить";
            this.btnAddBook.Click += new System.EventHandler(this.BtnAddBook_Click);
            // 
            // btnUpdateBook
            // 
            this.btnUpdateBook.Location = new System.Drawing.Point(872, 295);
            this.btnUpdateBook.Name = "btnUpdateBook";
            this.btnUpdateBook.Size = new System.Drawing.Size(133, 23);
            this.btnUpdateBook.TabIndex = 26;
            this.btnUpdateBook.Text = "Сохранить изм.";
            this.btnUpdateBook.Click += new System.EventHandler(this.BtnUpdateBook_Click);
            // 
            // btnDeleteBook
            // 
            this.btnDeleteBook.Location = new System.Drawing.Point(730, 330);
            this.btnDeleteBook.Name = "btnDeleteBook";
            this.btnDeleteBook.Size = new System.Drawing.Size(275, 23);
            this.btnDeleteBook.TabIndex = 27;
            this.btnDeleteBook.Text = "Удалить выбранную";
            this.btnDeleteBook.Click += new System.EventHandler(this.BtnDeleteBook_Click);
            // 
            // lblOp
            // 
            this.lblOp.AutoSize = true;
            this.lblOp.Location = new System.Drawing.Point(730, 368);
            this.lblOp.Name = "lblOp";
            this.lblOp.Size = new System.Drawing.Size(148, 13);
            this.lblOp.TabIndex = 28;
            this.lblOp.Text = "Кол-во и причина списания:";
            // 
            // numOpQty
            // 
            this.numOpQty.Location = new System.Drawing.Point(730, 388);
            this.numOpQty.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numOpQty.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numOpQty.Name = "numOpQty";
            this.numOpQty.Size = new System.Drawing.Size(70, 20);
            this.numOpQty.TabIndex = 29;
            this.numOpQty.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // txtReason
            // 
            this.txtReason.Location = new System.Drawing.Point(810, 388);
            this.txtReason.Name = "txtReason";
            this.txtReason.Size = new System.Drawing.Size(195, 20);
            this.txtReason.TabIndex = 30;
            // 
            // btnSellBook
            // 
            this.btnSellBook.Location = new System.Drawing.Point(730, 422);
            this.btnSellBook.Name = "btnSellBook";
            this.btnSellBook.Size = new System.Drawing.Size(132, 35);
            this.btnSellBook.TabIndex = 31;
            this.btnSellBook.Text = "Продать";
            this.btnSellBook.Click += new System.EventHandler(this.BtnSellBook_Click);
            // 
            // btnWriteOffBook
            // 
            this.btnWriteOffBook.Location = new System.Drawing.Point(872, 422);
            this.btnWriteOffBook.Name = "btnWriteOffBook";
            this.btnWriteOffBook.Size = new System.Drawing.Size(133, 35);
            this.btnWriteOffBook.TabIndex = 32;
            this.btnWriteOffBook.Text = "Списать";
            this.btnWriteOffBook.Click += new System.EventHandler(this.BtnWriteOffBook_Click);
            // 
            // tabPromos
            // 
            this.tabPromos.Controls.Add(this.lblPromo);
            this.tabPromos.Controls.Add(this.txtPromoTitle);
            this.tabPromos.Controls.Add(this.numPromoDiscount);
            this.tabPromos.Controls.Add(this.dtpPromoStart);
            this.tabPromos.Controls.Add(this.dtpPromoEnd);
            this.tabPromos.Controls.Add(this.btnCreatePromo);
            this.tabPromos.Controls.Add(this.cmbPromos);
            this.tabPromos.Controls.Add(this.btnApplyPromo);
            this.tabPromos.Controls.Add(this.btnRemovePromo);
            this.tabPromos.Controls.Add(this.dgvPromoBooks);
            this.tabPromos.Location = new System.Drawing.Point(4, 22);
            this.tabPromos.Name = "tabPromos";
            this.tabPromos.Size = new System.Drawing.Size(192, 74);
            this.tabPromos.TabIndex = 1;
            this.tabPromos.Text = "Акции";
            // 
            // lblPromo
            // 
            this.lblPromo.AutoSize = true;
            this.lblPromo.Location = new System.Drawing.Point(15, 4);
            this.lblPromo.Name = "lblPromo";
            this.lblPromo.Size = new System.Drawing.Size(239, 13);
            this.lblPromo.TabIndex = 0;
            this.lblPromo.Text = "Название акции, скидка (%) и даты действия:";
            // 
            // txtPromoTitle
            // 
            this.txtPromoTitle.Location = new System.Drawing.Point(15, 22);
            this.txtPromoTitle.Name = "txtPromoTitle";
            this.txtPromoTitle.Size = new System.Drawing.Size(200, 20);
            this.txtPromoTitle.TabIndex = 1;
            // 
            // numPromoDiscount
            // 
            this.numPromoDiscount.Location = new System.Drawing.Point(225, 22);
            this.numPromoDiscount.Maximum = new decimal(new int[] {
            99,
            0,
            0,
            0});
            this.numPromoDiscount.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numPromoDiscount.Name = "numPromoDiscount";
            this.numPromoDiscount.Size = new System.Drawing.Size(80, 20);
            this.numPromoDiscount.TabIndex = 2;
            this.numPromoDiscount.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // dtpPromoStart
            // 
            this.dtpPromoStart.Location = new System.Drawing.Point(315, 22);
            this.dtpPromoStart.Name = "dtpPromoStart";
            this.dtpPromoStart.Size = new System.Drawing.Size(130, 20);
            this.dtpPromoStart.TabIndex = 3;
            // 
            // dtpPromoEnd
            // 
            this.dtpPromoEnd.Location = new System.Drawing.Point(455, 22);
            this.dtpPromoEnd.Name = "dtpPromoEnd";
            this.dtpPromoEnd.Size = new System.Drawing.Size(130, 20);
            this.dtpPromoEnd.TabIndex = 4;
            // 
            // btnCreatePromo
            // 
            this.btnCreatePromo.Location = new System.Drawing.Point(595, 21);
            this.btnCreatePromo.Name = "btnCreatePromo";
            this.btnCreatePromo.Size = new System.Drawing.Size(130, 23);
            this.btnCreatePromo.TabIndex = 5;
            this.btnCreatePromo.Text = "Создать акцию";
            this.btnCreatePromo.Click += new System.EventHandler(this.BtnCreatePromo_Click);
            // 
            // cmbPromos
            // 
            this.cmbPromos.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPromos.Location = new System.Drawing.Point(15, 60);
            this.cmbPromos.Name = "cmbPromos";
            this.cmbPromos.Size = new System.Drawing.Size(290, 21);
            this.cmbPromos.TabIndex = 6;
            // 
            // btnApplyPromo
            // 
            this.btnApplyPromo.Location = new System.Drawing.Point(315, 59);
            this.btnApplyPromo.Name = "btnApplyPromo";
            this.btnApplyPromo.Size = new System.Drawing.Size(200, 23);
            this.btnApplyPromo.TabIndex = 7;
            this.btnApplyPromo.Text = "Назначить выбранной книге";
            this.btnApplyPromo.Click += new System.EventHandler(this.BtnApplyPromo_Click);
            // 
            // btnRemovePromo
            // 
            this.btnRemovePromo.Location = new System.Drawing.Point(525, 59);
            this.btnRemovePromo.Name = "btnRemovePromo";
            this.btnRemovePromo.Size = new System.Drawing.Size(200, 23);
            this.btnRemovePromo.TabIndex = 8;
            this.btnRemovePromo.Text = "Снять акцию с книги";
            this.btnRemovePromo.Click += new System.EventHandler(this.BtnRemovePromo_Click);
            // 
            // dgvPromoBooks
            // 
            this.dgvPromoBooks.AllowUserToAddRows = false;
            this.dgvPromoBooks.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPromoBooks.Location = new System.Drawing.Point(15, 100);
            this.dgvPromoBooks.Name = "dgvPromoBooks";
            this.dgvPromoBooks.ReadOnly = true;
            this.dgvPromoBooks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPromoBooks.Size = new System.Drawing.Size(985, 430);
            this.dgvPromoBooks.TabIndex = 9;
            // 
            // tabReservations
            // 
            this.tabReservations.Controls.Add(this.lblRes);
            this.tabReservations.Controls.Add(this.txtCustName);
            this.tabReservations.Controls.Add(this.txtCustPhone);
            this.tabReservations.Controls.Add(this.numResQty);
            this.tabReservations.Controls.Add(this.btnReserveBook);
            this.tabReservations.Controls.Add(this.btnCompleteRes);
            this.tabReservations.Controls.Add(this.btnCancelRes);
            this.tabReservations.Controls.Add(this.dgvReservations);
            this.tabReservations.Location = new System.Drawing.Point(4, 22);
            this.tabReservations.Name = "tabReservations";
            this.tabReservations.Size = new System.Drawing.Size(192, 74);
            this.tabReservations.TabIndex = 2;
            this.tabReservations.Text = "Отложенные (Бронь)";
            // 
            // lblRes
            // 
            this.lblRes.AutoSize = true;
            this.lblRes.Location = new System.Drawing.Point(15, 4);
            this.lblRes.Name = "lblRes";
            this.lblRes.Size = new System.Drawing.Size(217, 13);
            this.lblRes.TabIndex = 0;
            this.lblRes.Text = "ФИО покупателя, телефон и количество:";
            // 
            // txtCustName
            // 
            this.txtCustName.Location = new System.Drawing.Point(15, 22);
            this.txtCustName.Name = "txtCustName";
            this.txtCustName.Size = new System.Drawing.Size(200, 20);
            this.txtCustName.TabIndex = 1;
            // 
            // txtCustPhone
            // 
            this.txtCustPhone.Location = new System.Drawing.Point(225, 22);
            this.txtCustPhone.Name = "txtCustPhone";
            this.txtCustPhone.Size = new System.Drawing.Size(150, 20);
            this.txtCustPhone.TabIndex = 2;
            // 
            // numResQty
            // 
            this.numResQty.Location = new System.Drawing.Point(385, 22);
            this.numResQty.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numResQty.Name = "numResQty";
            this.numResQty.Size = new System.Drawing.Size(70, 20);
            this.numResQty.TabIndex = 3;
            this.numResQty.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnReserveBook
            // 
            this.btnReserveBook.Location = new System.Drawing.Point(465, 21);
            this.btnReserveBook.Name = "btnReserveBook";
            this.btnReserveBook.Size = new System.Drawing.Size(250, 23);
            this.btnReserveBook.TabIndex = 4;
            this.btnReserveBook.Text = "Отложить книгу (выбранную в Каталоге)";
            this.btnReserveBook.Click += new System.EventHandler(this.BtnReserveBook_Click);
            // 
            // btnCompleteRes
            // 
            this.btnCompleteRes.Location = new System.Drawing.Point(15, 60);
            this.btnCompleteRes.Name = "btnCompleteRes";
            this.btnCompleteRes.Size = new System.Drawing.Size(160, 23);
            this.btnCompleteRes.TabIndex = 5;
            this.btnCompleteRes.Text = "Выкупить (в продажу)";
            this.btnCompleteRes.Click += new System.EventHandler(this.BtnCompleteRes_Click);
            // 
            // btnCancelRes
            // 
            this.btnCancelRes.Location = new System.Drawing.Point(185, 60);
            this.btnCancelRes.Name = "btnCancelRes";
            this.btnCancelRes.Size = new System.Drawing.Size(160, 23);
            this.btnCancelRes.TabIndex = 6;
            this.btnCancelRes.Text = "Отменить бронь";
            this.btnCancelRes.Click += new System.EventHandler(this.BtnCancelRes_Click);
            // 
            // dgvReservations
            // 
            this.dgvReservations.AllowUserToAddRows = false;
            this.dgvReservations.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReservations.Location = new System.Drawing.Point(15, 100);
            this.dgvReservations.Name = "dgvReservations";
            this.dgvReservations.ReadOnly = true;
            this.dgvReservations.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReservations.Size = new System.Drawing.Size(985, 430);
            this.dgvReservations.TabIndex = 7;
            // 
            // tabAnalytics
            // 
            this.tabAnalytics.Controls.Add(this.rbDay);
            this.tabAnalytics.Controls.Add(this.rbWeek);
            this.tabAnalytics.Controls.Add(this.rbMonth);
            this.tabAnalytics.Controls.Add(this.rbYear);
            this.tabAnalytics.Controls.Add(this.btnRepNew);
            this.tabAnalytics.Controls.Add(this.btnRepTopBooks);
            this.tabAnalytics.Controls.Add(this.btnRepTopAuthors);
            this.tabAnalytics.Controls.Add(this.btnRepTopGenres);
            this.tabAnalytics.Controls.Add(this.dgvAnalytics);
            this.tabAnalytics.Location = new System.Drawing.Point(4, 22);
            this.tabAnalytics.Name = "tabAnalytics";
            this.tabAnalytics.Size = new System.Drawing.Size(192, 74);
            this.tabAnalytics.TabIndex = 3;
            this.tabAnalytics.Text = "Аналитика и списки";
            // 
            // rbDay
            // 
            this.rbDay.AutoSize = true;
            this.rbDay.Checked = true;
            this.rbDay.Location = new System.Drawing.Point(15, 20);
            this.rbDay.Name = "rbDay";
            this.rbDay.Size = new System.Drawing.Size(65, 17);
            this.rbDay.TabIndex = 0;
            this.rbDay.TabStop = true;
            this.rbDay.Text = "За день";
            // 
            // rbWeek
            // 
            this.rbWeek.AutoSize = true;
            this.rbWeek.Location = new System.Drawing.Point(100, 20);
            this.rbWeek.Name = "rbWeek";
            this.rbWeek.Size = new System.Drawing.Size(79, 17);
            this.rbWeek.TabIndex = 1;
            this.rbWeek.Text = "За неделю";
            // 
            // rbMonth
            // 
            this.rbMonth.AutoSize = true;
            this.rbMonth.Location = new System.Drawing.Point(200, 20);
            this.rbMonth.Name = "rbMonth";
            this.rbMonth.Size = new System.Drawing.Size(73, 17);
            this.rbMonth.TabIndex = 2;
            this.rbMonth.Text = "За месяц";
            // 
            // rbYear
            // 
            this.rbYear.AutoSize = true;
            this.rbYear.Location = new System.Drawing.Point(300, 20);
            this.rbYear.Name = "rbYear";
            this.rbYear.Size = new System.Drawing.Size(58, 17);
            this.rbYear.TabIndex = 3;
            this.rbYear.Text = "За год";
            // 
            // btnRepNew
            // 
            this.btnRepNew.Location = new System.Drawing.Point(15, 55);
            this.btnRepNew.Name = "btnRepNew";
            this.btnRepNew.Size = new System.Drawing.Size(180, 23);
            this.btnRepNew.TabIndex = 4;
            this.btnRepNew.Text = "Список новинок";
            this.btnRepNew.Click += new System.EventHandler(this.BtnRepNew_Click);
            // 
            // btnRepTopBooks
            // 
            this.btnRepTopBooks.Location = new System.Drawing.Point(205, 55);
            this.btnRepTopBooks.Name = "btnRepTopBooks";
            this.btnRepTopBooks.Size = new System.Drawing.Size(180, 23);
            this.btnRepTopBooks.TabIndex = 5;
            this.btnRepTopBooks.Text = "Топ продаваемых книг";
            this.btnRepTopBooks.Click += new System.EventHandler(this.BtnRepTopBooks_Click);
            // 
            // btnRepTopAuthors
            // 
            this.btnRepTopAuthors.Location = new System.Drawing.Point(395, 55);
            this.btnRepTopAuthors.Name = "btnRepTopAuthors";
            this.btnRepTopAuthors.Size = new System.Drawing.Size(180, 23);
            this.btnRepTopAuthors.TabIndex = 6;
            this.btnRepTopAuthors.Text = "Популярные авторы";
            this.btnRepTopAuthors.Click += new System.EventHandler(this.BtnRepTopAuthors_Click);
            // 
            // btnRepTopGenres
            // 
            this.btnRepTopGenres.Location = new System.Drawing.Point(585, 55);
            this.btnRepTopGenres.Name = "btnRepTopGenres";
            this.btnRepTopGenres.Size = new System.Drawing.Size(180, 23);
            this.btnRepTopGenres.TabIndex = 7;
            this.btnRepTopGenres.Text = "Популярные жанры";
            this.btnRepTopGenres.Click += new System.EventHandler(this.BtnRepTopGenres_Click);
            // 
            // dgvAnalytics
            // 
            this.dgvAnalytics.AllowUserToAddRows = false;
            this.dgvAnalytics.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAnalytics.Location = new System.Drawing.Point(15, 95);
            this.dgvAnalytics.Name = "dgvAnalytics";
            this.dgvAnalytics.ReadOnly = true;
            this.dgvAnalytics.Size = new System.Drawing.Size(985, 435);
            this.dgvAnalytics.TabIndex = 8;
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(1024, 575);
            this.Controls.Add(this.tabControl);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "АИС «Книжный магазин»";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.tabControl.ResumeLayout(false);
            this.tabCatalog.ResumeLayout(false);
            this.tabCatalog.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPages)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCostPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSellPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numOpQty)).EndInit();
            this.tabPromos.ResumeLayout(false);
            this.tabPromos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPromoDiscount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPromoBooks)).EndInit();
            this.tabReservations.ResumeLayout(false);
            this.tabReservations.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numResQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReservations)).EndInit();
            this.tabAnalytics.ResumeLayout(false);
            this.tabAnalytics.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAnalytics)).EndInit();
            this.ResumeLayout(false);

        }
    }
}