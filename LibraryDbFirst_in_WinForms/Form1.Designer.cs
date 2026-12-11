namespace LibraryDbFirst_in_WinForms
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        private void InitializeComponent()
        {
            this.dgvData = new System.Windows.Forms.DataGridView();
            this.btnShowBooks = new System.Windows.Forms.Button();
            this.btnShowAuthors = new System.Windows.Forms.Button();
            this.btnShowPublishers = new System.Windows.Forms.Button();
            this.grpBook = new System.Windows.Forms.GroupBox();
            this.btnAddBook = new System.Windows.Forms.Button();
            this.cmbPublisher = new System.Windows.Forms.ComboBox();
            this.cmbAuthor = new System.Windows.Forms.ComboBox();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.txtPages = new System.Windows.Forms.TextBox();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.lblPub = new System.Windows.Forms.Label();
            this.lblAuthor = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblPages = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpAuthor = new System.Windows.Forms.GroupBox();
            this.btnAddAuthor = new System.Windows.Forms.Button();
            this.txtAuthorLast = new System.Windows.Forms.TextBox();
            this.txtAuthorFirst = new System.Windows.Forms.TextBox();
            this.lblAuthorLast = new System.Windows.Forms.Label();
            this.lblAuthorFirst = new System.Windows.Forms.Label();
            this.grpPublisher = new System.Windows.Forms.GroupBox();
            this.btnAddPublisher = new System.Windows.Forms.Button();
            this.txtPubAddress = new System.Windows.Forms.TextBox();
            this.txtPubName = new System.Windows.Forms.TextBox();
            this.lblPubAddress = new System.Windows.Forms.Label();
            this.lblPubName = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).BeginInit();
            this.grpBook.SuspendLayout();
            this.grpAuthor.SuspendLayout();
            this.grpPublisher.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvData
            // 
            this.dgvData.AllowUserToAddRows = false;
            this.dgvData.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvData.Location = new System.Drawing.Point(12, 50);
            this.dgvData.Name = "dgvData";
            this.dgvData.ReadOnly = true;
            this.dgvData.Size = new System.Drawing.Size(580, 380);
            this.dgvData.TabIndex = 0;
            // 
            // btnShowBooks
            // 
            this.btnShowBooks.Location = new System.Drawing.Point(12, 12);
            this.btnShowBooks.Name = "btnShowBooks";
            this.btnShowBooks.Size = new System.Drawing.Size(140, 30);
            this.btnShowBooks.TabIndex = 1;
            this.btnShowBooks.Text = "Показать книги";
            this.btnShowBooks.UseVisualStyleBackColor = true;
            this.btnShowBooks.Click += new System.EventHandler(this.btnShowBooks_Click);
            // 
            // btnShowAuthors
            // 
            this.btnShowAuthors.Location = new System.Drawing.Point(158, 12);
            this.btnShowAuthors.Name = "btnShowAuthors";
            this.btnShowAuthors.Size = new System.Drawing.Size(140, 30);
            this.btnShowAuthors.TabIndex = 2;
            this.btnShowAuthors.Text = "Показать авторов";
            this.btnShowAuthors.UseVisualStyleBackColor = true;
            this.btnShowAuthors.Click += new System.EventHandler(this.btnShowAuthors_Click);
            // 
            // btnShowPublishers
            // 
            this.btnShowPublishers.Location = new System.Drawing.Point(304, 12);
            this.btnShowPublishers.Name = "btnShowPublishers";
            this.btnShowPublishers.Size = new System.Drawing.Size(160, 30);
            this.btnShowPublishers.TabIndex = 3;
            this.btnShowPublishers.Text = "Показать издательства";
            this.btnShowPublishers.UseVisualStyleBackColor = true;
            this.btnShowPublishers.Click += new System.EventHandler(this.btnShowPublishers_Click);
            // 
            // grpBook
            // 
            this.grpBook.Controls.Add(this.btnAddBook);
            this.grpBook.Controls.Add(this.cmbPublisher);
            this.grpBook.Controls.Add(this.cmbAuthor);
            this.grpBook.Controls.Add(this.txtPrice);
            this.grpBook.Controls.Add(this.txtPages);
            this.grpBook.Controls.Add(this.txtTitle);
            this.grpBook.Controls.Add(this.lblPub);
            this.grpBook.Controls.Add(this.lblAuthor);
            this.grpBook.Controls.Add(this.lblPrice);
            this.grpBook.Controls.Add(this.lblPages);
            this.grpBook.Controls.Add(this.lblTitle);
            this.grpBook.Location = new System.Drawing.Point(605, 12);
            this.grpBook.Name = "grpBook";
            this.grpBook.Size = new System.Drawing.Size(270, 195);
            this.grpBook.TabIndex = 4;
            this.grpBook.TabStop = false;
            this.grpBook.Text = "Добавить книгу";
            // 
            // btnAddBook
            // 
            this.btnAddBook.Location = new System.Drawing.Point(95, 156);
            this.btnAddBook.Name = "btnAddBook";
            this.btnAddBook.Size = new System.Drawing.Size(160, 28);
            this.btnAddBook.TabIndex = 0;
            this.btnAddBook.Text = "Добавить книгу";
            this.btnAddBook.Click += new System.EventHandler(this.btnAddBook_Click);
            // 
            // cmbPublisher
            // 
            this.cmbPublisher.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPublisher.Location = new System.Drawing.Point(95, 127);
            this.cmbPublisher.Name = "cmbPublisher";
            this.cmbPublisher.Size = new System.Drawing.Size(160, 21);
            this.cmbPublisher.TabIndex = 1;
            // 
            // cmbAuthor
            // 
            this.cmbAuthor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAuthor.Location = new System.Drawing.Point(95, 100);
            this.cmbAuthor.Name = "cmbAuthor";
            this.cmbAuthor.Size = new System.Drawing.Size(160, 21);
            this.cmbAuthor.TabIndex = 2;
            // 
            // txtPrice
            // 
            this.txtPrice.Location = new System.Drawing.Point(95, 74);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(160, 20);
            this.txtPrice.TabIndex = 3;
            // 
            // txtPages
            // 
            this.txtPages.Location = new System.Drawing.Point(95, 48);
            this.txtPages.Name = "txtPages";
            this.txtPages.Size = new System.Drawing.Size(160, 20);
            this.txtPages.TabIndex = 4;
            // 
            // txtTitle
            // 
            this.txtTitle.Location = new System.Drawing.Point(95, 22);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(160, 20);
            this.txtTitle.TabIndex = 5;
            // 
            // lblPub
            // 
            this.lblPub.AutoSize = true;
            this.lblPub.Location = new System.Drawing.Point(10, 130);
            this.lblPub.Name = "lblPub";
            this.lblPub.Size = new System.Drawing.Size(82, 13);
            this.lblPub.TabIndex = 6;
            this.lblPub.Text = "Издательство:";
            // 
            // lblAuthor
            // 
            this.lblAuthor.AutoSize = true;
            this.lblAuthor.Location = new System.Drawing.Point(10, 103);
            this.lblAuthor.Name = "lblAuthor";
            this.lblAuthor.Size = new System.Drawing.Size(40, 13);
            this.lblAuthor.TabIndex = 7;
            this.lblAuthor.Text = "Автор:";
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(10, 77);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(36, 13);
            this.lblPrice.TabIndex = 8;
            this.lblPrice.Text = "Цена:";
            // 
            // lblPages
            // 
            this.lblPages.AutoSize = true;
            this.lblPages.Location = new System.Drawing.Point(10, 51);
            this.lblPages.Name = "lblPages";
            this.lblPages.Size = new System.Drawing.Size(52, 13);
            this.lblPages.TabIndex = 9;
            this.lblPages.Text = "Страниц:";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(10, 25);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(60, 13);
            this.lblTitle.TabIndex = 10;
            this.lblTitle.Text = "Название:";
            // 
            // grpAuthor
            // 
            this.grpAuthor.Controls.Add(this.btnAddAuthor);
            this.grpAuthor.Controls.Add(this.txtAuthorLast);
            this.grpAuthor.Controls.Add(this.txtAuthorFirst);
            this.grpAuthor.Controls.Add(this.lblAuthorLast);
            this.grpAuthor.Controls.Add(this.lblAuthorFirst);
            this.grpAuthor.Location = new System.Drawing.Point(605, 215);
            this.grpAuthor.Name = "grpAuthor";
            this.grpAuthor.Size = new System.Drawing.Size(270, 105);
            this.grpAuthor.TabIndex = 5;
            this.grpAuthor.TabStop = false;
            this.grpAuthor.Text = "Добавить автора";
            // 
            // btnAddAuthor
            // 
            this.btnAddAuthor.Location = new System.Drawing.Point(95, 71);
            this.btnAddAuthor.Name = "btnAddAuthor";
            this.btnAddAuthor.Size = new System.Drawing.Size(160, 25);
            this.btnAddAuthor.TabIndex = 0;
            this.btnAddAuthor.Text = "Добавить автора";
            this.btnAddAuthor.Click += new System.EventHandler(this.btnAddAuthor_Click);
            // 
            // txtAuthorLast
            // 
            this.txtAuthorLast.Location = new System.Drawing.Point(95, 45);
            this.txtAuthorLast.Name = "txtAuthorLast";
            this.txtAuthorLast.Size = new System.Drawing.Size(160, 20);
            this.txtAuthorLast.TabIndex = 1;
            // 
            // txtAuthorFirst
            // 
            this.txtAuthorFirst.Location = new System.Drawing.Point(95, 19);
            this.txtAuthorFirst.Name = "txtAuthorFirst";
            this.txtAuthorFirst.Size = new System.Drawing.Size(160, 20);
            this.txtAuthorFirst.TabIndex = 2;
            // 
            // lblAuthorLast
            // 
            this.lblAuthorLast.AutoSize = true;
            this.lblAuthorLast.Location = new System.Drawing.Point(10, 48);
            this.lblAuthorLast.Name = "lblAuthorLast";
            this.lblAuthorLast.Size = new System.Drawing.Size(59, 13);
            this.lblAuthorLast.TabIndex = 3;
            this.lblAuthorLast.Text = "Фамилия:";
            // 
            // lblAuthorFirst
            // 
            this.lblAuthorFirst.AutoSize = true;
            this.lblAuthorFirst.Location = new System.Drawing.Point(10, 22);
            this.lblAuthorFirst.Name = "lblAuthorFirst";
            this.lblAuthorFirst.Size = new System.Drawing.Size(32, 13);
            this.lblAuthorFirst.TabIndex = 4;
            this.lblAuthorFirst.Text = "Имя:";
            // 
            // grpPublisher
            // 
            this.grpPublisher.Controls.Add(this.btnAddPublisher);
            this.grpPublisher.Controls.Add(this.txtPubAddress);
            this.grpPublisher.Controls.Add(this.txtPubName);
            this.grpPublisher.Controls.Add(this.lblPubAddress);
            this.grpPublisher.Controls.Add(this.lblPubName);
            this.grpPublisher.Location = new System.Drawing.Point(605, 326);
            this.grpPublisher.Name = "grpPublisher";
            this.grpPublisher.Size = new System.Drawing.Size(270, 105);
            this.grpPublisher.TabIndex = 6;
            this.grpPublisher.TabStop = false;
            this.grpPublisher.Text = "Добавить издательство";
            // 
            // btnAddPublisher
            // 
            this.btnAddPublisher.Location = new System.Drawing.Point(95, 71);
            this.btnAddPublisher.Name = "btnAddPublisher";
            this.btnAddPublisher.Size = new System.Drawing.Size(160, 25);
            this.btnAddPublisher.TabIndex = 0;
            this.btnAddPublisher.Text = "Добавить издательство";
            this.btnAddPublisher.Click += new System.EventHandler(this.btnAddPublisher_Click);
            // 
            // txtPubAddress
            // 
            this.txtPubAddress.Location = new System.Drawing.Point(95, 45);
            this.txtPubAddress.Name = "txtPubAddress";
            this.txtPubAddress.Size = new System.Drawing.Size(160, 20);
            this.txtPubAddress.TabIndex = 1;
            // 
            // txtPubName
            // 
            this.txtPubName.Location = new System.Drawing.Point(95, 19);
            this.txtPubName.Name = "txtPubName";
            this.txtPubName.Size = new System.Drawing.Size(160, 20);
            this.txtPubName.TabIndex = 2;
            // 
            // lblPubAddress
            // 
            this.lblPubAddress.AutoSize = true;
            this.lblPubAddress.Location = new System.Drawing.Point(10, 48);
            this.lblPubAddress.Name = "lblPubAddress";
            this.lblPubAddress.Size = new System.Drawing.Size(41, 13);
            this.lblPubAddress.TabIndex = 3;
            this.lblPubAddress.Text = "Адрес:";
            // 
            // lblPubName
            // 
            this.lblPubName.AutoSize = true;
            this.lblPubName.Location = new System.Drawing.Point(10, 22);
            this.lblPubName.Name = "lblPubName";
            this.lblPubName.Size = new System.Drawing.Size(60, 13);
            this.lblPubName.TabIndex = 4;
            this.lblPubName.Text = "Название:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(890, 445);
            this.Controls.Add(this.grpPublisher);
            this.Controls.Add(this.grpAuthor);
            this.Controls.Add(this.grpBook);
            this.Controls.Add(this.btnShowPublishers);
            this.Controls.Add(this.btnShowAuthors);
            this.Controls.Add(this.btnShowBooks);
            this.Controls.Add(this.dgvData);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Библиотека (Library2)";
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).EndInit();
            this.grpBook.ResumeLayout(false);
            this.grpBook.PerformLayout();
            this.grpAuthor.ResumeLayout(false);
            this.grpAuthor.PerformLayout();
            this.grpPublisher.ResumeLayout(false);
            this.grpPublisher.PerformLayout();
            this.ResumeLayout(false);

        }
        #endregion
        private System.Windows.Forms.DataGridView dgvData;
        private System.Windows.Forms.Button btnShowBooks;
        private System.Windows.Forms.Button btnShowAuthors;
        private System.Windows.Forms.Button btnShowPublishers;
        private System.Windows.Forms.GroupBox grpBook;
        private System.Windows.Forms.Button btnAddBook;
        private System.Windows.Forms.ComboBox cmbPublisher;
        private System.Windows.Forms.ComboBox cmbAuthor;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.TextBox txtPages;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.Label lblPub;
        private System.Windows.Forms.Label lblAuthor;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblPages;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpAuthor;
        private System.Windows.Forms.Button btnAddAuthor;
        private System.Windows.Forms.TextBox txtAuthorLast;
        private System.Windows.Forms.TextBox txtAuthorFirst;
        private System.Windows.Forms.Label lblAuthorLast;
        private System.Windows.Forms.Label lblAuthorFirst;
        private System.Windows.Forms.GroupBox grpPublisher;
        private System.Windows.Forms.Button btnAddPublisher;
        private System.Windows.Forms.TextBox txtPubAddress;
        private System.Windows.Forms.TextBox txtPubName;
        private System.Windows.Forms.Label lblPubAddress;
        private System.Windows.Forms.Label lblPubName;
    }
}