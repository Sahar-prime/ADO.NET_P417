using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace BookStore
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            dtpPromoEnd.Value = DateTime.Today.AddDays(7);
            RefreshAllData();
        }

        private void RefreshAllData()
        {
            LoadFilters();
            LoadBooks();
            LoadPromotions();
            LoadReservations();
        }

        private void LoadFilters()
        {
            DataTable dtAuthors = DbHelper.ExecuteQuery("SELECT 0 AS Id, 'Все авторы' AS FullName UNION ALL SELECT Id, FullName FROM Authors");
            cmbFilterAuthor.DataSource = dtAuthors;
            cmbFilterAuthor.DisplayMember = "FullName";
            cmbFilterAuthor.ValueMember = "Id";

            DataTable dtGenres = DbHelper.ExecuteQuery("SELECT 0 AS Id, 'Все жанры' AS Name UNION ALL SELECT Id, Name FROM Genres");
            cmbFilterGenre.DataSource = dtGenres;
            cmbFilterGenre.DisplayMember = "Name";
            cmbFilterGenre.ValueMember = "Id";

            DataTable dtPrevBooks = DbHelper.ExecuteQuery("SELECT Id, Title FROM Books");
            cmbPrevBook.DataSource = dtPrevBooks;
            cmbPrevBook.DisplayMember = "Title";
            cmbPrevBook.ValueMember = "Id";
        }

        private void LoadBooks()
        {
            string query = @"
                SELECT b.Id, b.Title AS [Название], a.FullName AS [Автор], p.Name AS [Издательство],
                       g.Name AS [Жанр], b.Pages AS [Стр.], b.PublishYear AS [Год],
                       b.CostPrice AS [Себест.], b.SellingPrice AS [Цена], b.StockQuantity AS [Остаток],
                       b.IsSequel AS [Продолжение], b.PreviousBookId,
                       ISNULL(pr.Title + ' (-' + CAST(pr.DiscountPercent AS VARCHAR) + '%)', 'Нет') AS [Акция],
                       ISNULL(pr.DiscountPercent, 0) AS DiscountPercent
                FROM Books b
                JOIN Authors a ON b.AuthorId = a.Id
                JOIN Publishers p ON b.PublisherId = p.Id
                JOIN Genres g ON b.GenreId = g.Id
                LEFT JOIN Promotions pr ON b.PromotionId = pr.Id AND CAST(GETDATE() AS DATE) BETWEEN pr.StartDate AND pr.EndDate
                WHERE (@title = '' OR b.Title LIKE '%' + @title + '%')
                  AND (@authorId = 0 OR b.AuthorId = @authorId)
                  AND (@genreId = 0 OR b.GenreId = @genreId)";

            int authorId = cmbFilterAuthor.SelectedValue is int aId ? aId : 0;
            int genreId = cmbFilterGenre.SelectedValue is int gId ? gId : 0;

            DataTable dt = DbHelper.ExecuteQuery(query,
                new SqlParameter("@title", txtSearchTitle.Text.Trim()),
                new SqlParameter("@authorId", authorId),
                new SqlParameter("@genreId", genreId));

            dgvBooks.DataSource = dt;
            dgvPromoBooks.DataSource = dt.Copy();

            if (dgvBooks.Columns["PreviousBookId"] != null) dgvBooks.Columns["PreviousBookId"].Visible = false;
            if (dgvBooks.Columns["DiscountPercent"] != null) dgvBooks.Columns["DiscountPercent"].Visible = false;
            if (dgvPromoBooks.Columns["PreviousBookId"] != null) dgvPromoBooks.Columns["PreviousBookId"].Visible = false;
            if (dgvPromoBooks.Columns["DiscountPercent"] != null) dgvPromoBooks.Columns["DiscountPercent"].Visible = false;
        }

        private void BtnResetSearch_Click(object sender, EventArgs e)
        {
            txtSearchTitle.Clear();
            cmbFilterAuthor.SelectedIndex = 0;
            cmbFilterGenre.SelectedIndex = 0;
            LoadBooks();
        }

        private void DgvBooks_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentRow == null) return;
            var row = dgvBooks.CurrentRow;
            txtTitle.Text = row.Cells["Название"].Value.ToString();
            txtAuthor.Text = row.Cells["Автор"].Value.ToString();
            txtPublisher.Text = row.Cells["Издательство"].Value.ToString();
            txtGenre.Text = row.Cells["Жанр"].Value.ToString();
            numPages.Value = Convert.ToDecimal(row.Cells["Стр."].Value);
            numYear.Value = Convert.ToDecimal(row.Cells["Год"].Value);
            numCostPrice.Value = Convert.ToDecimal(row.Cells["Себест."].Value);
            numSellPrice.Value = Convert.ToDecimal(row.Cells["Цена"].Value);
            numStock.Value = Convert.ToDecimal(row.Cells["Остаток"].Value);
            chkIsSequel.Checked = Convert.ToBoolean(row.Cells["Продолжение"].Value);

            if (row.Cells["PreviousBookId"].Value != DBNull.Value)
                cmbPrevBook.SelectedValue = Convert.ToInt32(row.Cells["PreviousBookId"].Value);
        }

        private int GetOrCreateLookupId(string table, string column, string value)
        {
            object id = DbHelper.ExecuteScalar($"SELECT Id FROM {table} WHERE {column} = @val", new SqlParameter("@val", value));
            if (id != null) return Convert.ToInt32(id);

            return Convert.ToInt32(DbHelper.ExecuteScalar($"INSERT INTO {table} ({column}) OUTPUT INSERTED.Id VALUES (@val)", new SqlParameter("@val", value)));
        }

        private void BtnAddBook_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtAuthor.Text) ||
                string.IsNullOrWhiteSpace(txtPublisher.Text) || string.IsNullOrWhiteSpace(txtGenre.Text))
            {
                MessageBox.Show("Заполните название, автора, издательство и жанр!");
                return;
            }

            int authorId = GetOrCreateLookupId("Authors", "FullName", txtAuthor.Text.Trim());
            int pubId = GetOrCreateLookupId("Publishers", "Name", txtPublisher.Text.Trim());
            int genreId = GetOrCreateLookupId("Genres", "Name", txtGenre.Text.Trim());
            object prevId = (chkIsSequel.Checked && cmbPrevBook.SelectedValue != null) ? cmbPrevBook.SelectedValue : DBNull.Value;

            string query = @"INSERT INTO Books (Title, AuthorId, PublisherId, GenreId, Pages, PublishYear, CostPrice, SellingPrice, IsSequel, PreviousBookId, StockQuantity)
                             VALUES (@title, @aId, @pId, @gId, @pages, @year, @cost, @sell, @seq, @prev, @stock)";

            DbHelper.ExecuteNonQuery(query,
                new SqlParameter("@title", txtTitle.Text.Trim()),
                new SqlParameter("@aId", authorId),
                new SqlParameter("@pId", pubId),
                new SqlParameter("@gId", genreId),
                new SqlParameter("@pages", (int)numPages.Value),
                new SqlParameter("@year", (int)numYear.Value),
                new SqlParameter("@cost", numCostPrice.Value),
                new SqlParameter("@sell", numSellPrice.Value),
                new SqlParameter("@seq", chkIsSequel.Checked),
                new SqlParameter("@prev", prevId),
                new SqlParameter("@stock", (int)numStock.Value));

            RefreshAllData();
            MessageBox.Show("Книга добавлена!");
        }

        private void BtnUpdateBook_Click(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentRow == null) return;
            int bookId = Convert.ToInt32(dgvBooks.CurrentRow.Cells["Id"].Value);

            int authorId = GetOrCreateLookupId("Authors", "FullName", txtAuthor.Text.Trim());
            int pubId = GetOrCreateLookupId("Publishers", "Name", txtPublisher.Text.Trim());
            int genreId = GetOrCreateLookupId("Genres", "Name", txtGenre.Text.Trim());
            object prevId = (chkIsSequel.Checked && cmbPrevBook.SelectedValue != null) ? cmbPrevBook.SelectedValue : DBNull.Value;

            if (prevId != DBNull.Value && Convert.ToInt32(prevId) == bookId)
            {
                MessageBox.Show("Книга не может быть продолжением самой себя!");
                return;
            }

            string query = @"UPDATE Books SET Title=@title, AuthorId=@aId, PublisherId=@pId, GenreId=@gId,
                             Pages=@pages, PublishYear=@year, CostPrice=@cost, SellingPrice=@sell,
                             IsSequel=@seq, PreviousBookId=@prev, StockQuantity=@stock WHERE Id=@id";

            DbHelper.ExecuteNonQuery(query,
                new SqlParameter("@id", bookId),
                new SqlParameter("@title", txtTitle.Text.Trim()),
                new SqlParameter("@aId", authorId),
                new SqlParameter("@pId", pubId),
                new SqlParameter("@gId", genreId),
                new SqlParameter("@pages", (int)numPages.Value),
                new SqlParameter("@year", (int)numYear.Value),
                new SqlParameter("@cost", numCostPrice.Value),
                new SqlParameter("@sell", numSellPrice.Value),
                new SqlParameter("@seq", chkIsSequel.Checked),
                new SqlParameter("@prev", prevId),
                new SqlParameter("@stock", (int)numStock.Value));

            RefreshAllData();
            MessageBox.Show("Изменения сохранены!");
        }

        private void BtnDeleteBook_Click(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentRow == null) return;
            int bookId = Convert.ToInt32(dgvBooks.CurrentRow.Cells["Id"].Value);

            try
            {
                DbHelper.ExecuteNonQuery("DELETE FROM Books WHERE Id = @id", new SqlParameter("@id", bookId));
                RefreshAllData();
                MessageBox.Show("Книга удалена.");
            }
            catch (SqlException)
            {
                MessageBox.Show("Нельзя удалить книгу, по которой уже были продажи, списания или брони!");
            }
        }
        private void BtnSellBook_Click(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentRow == null) return;
            int bookId = Convert.ToInt32(dgvBooks.CurrentRow.Cells["Id"].Value);
            int stock = Convert.ToInt32(dgvBooks.CurrentRow.Cells["Остаток"].Value);
            int qty = (int)numOpQty.Value;
            if (qty > stock)
            {
                MessageBox.Show("Недостаточно книг на складе!");
                return;
            }
            decimal basePrice = Convert.ToDecimal(dgvBooks.CurrentRow.Cells["Цена"].Value);
            decimal discount = Convert.ToDecimal(dgvBooks.CurrentRow.Cells["DiscountPercent"].Value);
            decimal finalPrice = Math.Round(basePrice * (1 - discount / 100m), 2);
            using (SqlConnection conn = new SqlConnection(DbHelper.ConnectionString))
            {
                conn.Open();
                SqlTransaction tx = conn.BeginTransaction();
                try
                {
                    SqlCommand cmdStock = new SqlCommand("UPDATE Books SET StockQuantity = StockQuantity - @qty WHERE Id = @bId", conn, tx);
                    cmdStock.Parameters.AddWithValue("@qty", qty);
                    cmdStock.Parameters.AddWithValue("@bId", bookId);
                    cmdStock.ExecuteNonQuery();
                    SqlCommand cmdSale = new SqlCommand("INSERT INTO Sales (BookId, Quantity, FinalPrice) VALUES (@bId, @qty, @price)", conn, tx);
                    cmdSale.Parameters.AddWithValue("@bId", bookId);
                    cmdSale.Parameters.AddWithValue("@qty", qty);
                    cmdSale.Parameters.AddWithValue("@price", finalPrice * qty);
                    cmdSale.ExecuteNonQuery();
                    tx.Commit();
                    LoadBooks();
                    MessageBox.Show($"Продано! Итоговая сумма: {finalPrice * qty} руб.");
                }
                catch
                {
                    tx.Rollback();
                    MessageBox.Show("Ошибка при проведении продажи.");
                }
            }
        }
        private void BtnWriteOffBook_Click(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentRow == null) return;
            int bookId = Convert.ToInt32(dgvBooks.CurrentRow.Cells["Id"].Value);
            int stock = Convert.ToInt32(dgvBooks.CurrentRow.Cells["Остаток"].Value);
            int qty = (int)numOpQty.Value;
            if (qty > stock)
            {
                MessageBox.Show("Нельзя списать больше, чем есть в наличии!");
                return;
            }
            using (SqlConnection conn = new SqlConnection(DbHelper.ConnectionString))
            {
                conn.Open();
                SqlTransaction tx = conn.BeginTransaction();
                try
                {
                    SqlCommand cmdStock = new SqlCommand("UPDATE Books SET StockQuantity = StockQuantity - @qty WHERE Id = @bId", conn, tx);
                    cmdStock.Parameters.AddWithValue("@qty", qty);
                    cmdStock.Parameters.AddWithValue("@bId", bookId);
                    cmdStock.ExecuteNonQuery();
                    SqlCommand cmdWo = new SqlCommand("INSERT INTO WriteOffs (BookId, Quantity, Reason) VALUES (@bId, @qty, @reason)", conn, tx);
                    cmdWo.Parameters.AddWithValue("@bId", bookId);
                    cmdWo.Parameters.AddWithValue("@qty", qty);
                    cmdWo.Parameters.AddWithValue("@reason", string.IsNullOrWhiteSpace(txtReason.Text) ? "Не указана" : txtReason.Text.Trim());
                    cmdWo.ExecuteNonQuery();
                    tx.Commit();
                    txtReason.Clear();
                    LoadBooks();
                    MessageBox.Show("Книги списаны.");
                }
                catch
                {
                    tx.Rollback();
                    MessageBox.Show("Ошибка при списании.");
                }
            }
        }
        private void LoadPromotions()
        {
            DataTable dt = DbHelper.ExecuteQuery("SELECT Id, Title + ' (' + CAST(DiscountPercent AS VARCHAR) + '%)' AS Info FROM Promotions");
            cmbPromos.DataSource = dt;
            cmbPromos.DisplayMember = "Info";
            cmbPromos.ValueMember = "Id";
        }
        private void BtnCreatePromo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPromoTitle.Text)) return;
            DbHelper.ExecuteNonQuery("INSERT INTO Promotions (Title, DiscountPercent, StartDate, EndDate) VALUES (@t, @d, @s, @e)",
            new SqlParameter("@t", txtPromoTitle.Text.Trim()),
            new SqlParameter("@d", numPromoDiscount.Value),
            new SqlParameter("@s", dtpPromoStart.Value.Date),
            new SqlParameter("@e", dtpPromoEnd.Value.Date));
            txtPromoTitle.Clear();
            LoadPromotions();
            MessageBox.Show("Акция создана!");
        }
        private void BtnApplyPromo_Click(object sender, EventArgs e)
        {
            if (dgvPromoBooks.CurrentRow == null || cmbPromos.SelectedValue == null) return;
            int bookId = Convert.ToInt32(dgvPromoBooks.CurrentRow.Cells["Id"].Value);
            int promoId = Convert.ToInt32(cmbPromos.SelectedValue);
            DbHelper.ExecuteNonQuery("UPDATE Books SET PromotionId = @pId WHERE Id = @bId",
            new SqlParameter("@pId", promoId),
            new SqlParameter("@bId", bookId));
            LoadBooks();
        }
        private void BtnRemovePromo_Click(object sender, EventArgs e)
        {
            if (dgvPromoBooks.CurrentRow == null) return;
            int bookId = Convert.ToInt32(dgvPromoBooks.CurrentRow.Cells["Id"].Value);
            DbHelper.ExecuteNonQuery("UPDATE Books SET PromotionId = NULL WHERE Id = @bId", new SqlParameter("@bId", bookId));
            LoadBooks();
        }
        private void LoadReservations()
        {
            string query = @"SELECT r.Id, r.BookId, b.Title AS [Книга], r.CustomerName AS [Покупатель],
            r.CustomerPhone AS [Телефон], r.Quantity AS [Кол-во], r.ReserveDate AS [Дата брони],
            b.SellingPrice AS [Цена за шт.]
            FROM Reservations r
            JOIN Books b ON r.BookId = b.Id
            WHERE r.IsCompleted = 0";
            dgvReservations.DataSource = DbHelper.ExecuteQuery(query);
            if (dgvReservations.Columns["BookId"] != null) dgvReservations.Columns["BookId"].Visible = false;
        }
        private void BtnReserveBook_Click(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentRow == null || string.IsNullOrWhiteSpace(txtCustName.Text))
            {
                MessageBox.Show("Выберите книгу на вкладке «Каталог» и введите ФИО покупателя!");
                return;
            }
            int bookId = Convert.ToInt32(dgvBooks.CurrentRow.Cells["Id"].Value);
            int stock = Convert.ToInt32(dgvBooks.CurrentRow.Cells["Остаток"].Value);
            int qty = (int)numResQty.Value;
            if (qty > stock)
            {
                MessageBox.Show("Недостаточно книг в наличии для брони!");
                return;
            }
            DbHelper.ExecuteNonQuery("UPDATE Books SET StockQuantity = StockQuantity - @qty WHERE Id = @bId",
            new SqlParameter("@qty", qty),
            new SqlParameter("@bId", bookId));
            DbHelper.ExecuteNonQuery("INSERT INTO Reservations (BookId, CustomerName, CustomerPhone, Quantity) VALUES (@b, @c, @p, @q)",
            new SqlParameter("@b", bookId),
            new SqlParameter("@c", txtCustName.Text.Trim()),
            new SqlParameter("@p", txtCustPhone.Text.Trim()),
            new SqlParameter("@q", qty));
            txtCustName.Clear();
            txtCustPhone.Clear();
            LoadBooks();
            LoadReservations();
            MessageBox.Show("Книга отложена!");
        }
        private void BtnCompleteRes_Click(object sender, EventArgs e)
        {
            if (dgvReservations.CurrentRow == null) return;
            int resId = Convert.ToInt32(dgvReservations.CurrentRow.Cells["Id"].Value);
            int bookId = Convert.ToInt32(dgvReservations.CurrentRow.Cells["BookId"].Value);
            int qty = Convert.ToInt32(dgvReservations.CurrentRow.Cells["Кол-во"].Value);
            decimal price = Convert.ToDecimal(dgvReservations.CurrentRow.Cells["Цена за шт."].Value);
            DbHelper.ExecuteNonQuery("UPDATE Reservations SET IsCompleted = 1 WHERE Id = @rId", new SqlParameter("@rId", resId));
            DbHelper.ExecuteNonQuery("INSERT INTO Sales (BookId, Quantity, FinalPrice) VALUES (@b, @q, @p)",
            new SqlParameter("@b", bookId),
            new SqlParameter("@q", qty),
            new SqlParameter("@p", price * qty));
            LoadReservations();
            MessageBox.Show("Бронь выкуплена и оформлена в продажу!");
        }
        private void BtnCancelRes_Click(object sender, EventArgs e)
        {
            if (dgvReservations.CurrentRow == null) return;
            int resId = Convert.ToInt32(dgvReservations.CurrentRow.Cells["Id"].Value);
            int bookId = Convert.ToInt32(dgvReservations.CurrentRow.Cells["BookId"].Value);
            int qty = Convert.ToInt32(dgvReservations.CurrentRow.Cells["Кол-во"].Value);
            DbHelper.ExecuteNonQuery("UPDATE Reservations SET IsCompleted = 1 WHERE Id = @rId", new SqlParameter("@rId", resId));
            DbHelper.ExecuteNonQuery("UPDATE Books SET StockQuantity = StockQuantity + @qty WHERE Id = @bId",
            new SqlParameter("@qty", qty),
            new SqlParameter("@bId", bookId));
            LoadBooks();
            LoadReservations();
            MessageBox.Show("Бронь отменена, книги возвращены в остаток.");
        }

        private DateTime GetPeriodStartDate()
        {
            if (rbDay.Checked) return DateTime.Today;
            if (rbWeek.Checked) return DateTime.Today.AddDays(-7);
            if (rbMonth.Checked) return DateTime.Today.AddMonths(-1);
            return DateTime.Today.AddYears(-1);
        }
        private void BtnRepNew_Click(object sender, EventArgs e)
        {
            string query = @"SELECT TOP 20 b.Title AS [Название], a.FullName AS [Автор], b.PublishYear AS [Год издания],
            b.AddedDate AS [Дата поступления], b.SellingPrice AS [Цена]
            FROM Books b JOIN Authors a ON b.AuthorId = a.Id
            ORDER BY b.AddedDate DESC, b.PublishYear DESC";
            dgvAnalytics.DataSource = DbHelper.ExecuteQuery(query);
        }
        private void BtnRepTopBooks_Click(object sender, EventArgs e)
        {
            string query = @"SELECT TOP 10 b.Title AS [Книга], SUM(s.Quantity) AS [Продано шт.], SUM(s.FinalPrice) AS [Выручка]
            FROM Sales s JOIN Books b ON s.BookId = b.Id
            WHERE s.SaleDate >= @start
            GROUP BY b.Title ORDER BY [Продано шт.] DESC";
            dgvAnalytics.DataSource = DbHelper.ExecuteQuery(query, new SqlParameter("@start", GetPeriodStartDate()));
        }
        private void BtnRepTopAuthors_Click(object sender, EventArgs e)
        {
            string query = @"SELECT TOP 10 a.FullName AS [Автор], SUM(s.Quantity) AS [Продано книг]
            FROM Sales s JOIN Books b ON s.BookId = b.Id JOIN Authors a ON b.AuthorId = a.Id
            WHERE s.SaleDate >= @start
            GROUP BY a.FullName ORDER BY [Продано книг] DESC";
            dgvAnalytics.DataSource = DbHelper.ExecuteQuery(query, new SqlParameter("@start", GetPeriodStartDate()));
        }
        private void BtnRepTopGenres_Click(object sender, EventArgs e)
        {
            string query = @"SELECT TOP 10 g.Name AS [Жанр], SUM(s.Quantity) AS [Продано книг]
            FROM Sales s JOIN Books b ON s.BookId = b.Id JOIN Genres g ON b.GenreId = g.Id
            WHERE s.SaleDate >= @start
            GROUP BY g.Name ORDER BY [Продано книг] DESC";
            dgvAnalytics.DataSource = DbHelper.ExecuteQuery(query, new SqlParameter("@start", GetPeriodStartDate()));
        }

        private void ChkIsSequel_CheckedChanged(object sender, EventArgs e)
        {
            cmbPrevBook.Enabled = chkIsSequel.Checked;
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            LoadBooks();
        }
    }
}