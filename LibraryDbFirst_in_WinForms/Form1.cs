using System;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;

namespace LibraryDbFirst_in_WinForms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            LoadComboBoxes();
        }

        private void LoadComboBoxes()
        {
            using (var db = new Library2Entities())
            {
                cmbAuthor.DataSource = db.Author
                    .Select(a => 
                    new { a.Id, FullName = a.FirstName + " " + a.LastName })
                    .ToList();
                cmbAuthor.DisplayMember = "FullName";
                cmbAuthor.ValueMember = "Id";

                cmbPublisher.DataSource = db.Publisher.ToList();
                cmbPublisher.DisplayMember = "PublisherName";
                cmbPublisher.ValueMember = "Id";
            }
        }

        private void btnShowBooks_Click(object sender, EventArgs e)
        {
            using (var db = new Library2Entities())
            {
                var books = db.Book
                    .Include(b => b.Author)
                    .Include(b => b.Publisher)
                    .Select(b => new
                    {
                        b.Id,
                        Название = b.Title,
                        Автор = 
                        b.Author.FirstName + " " + b.Author.LastName,
                        Издательство = b.Publisher.PublisherName,
                        Страниц = b.Pages,
                        Цена = b.Price
                    })
                    .ToList();

                dgvData.DataSource = books;
            }
        }

        private void btnShowAuthors_Click(object sender, EventArgs e)
        {
            using (var db = new Library2Entities())
            {
                dgvData.DataSource = db.Author
                    .Select(a => 
                    new { a.Id, Имя = a.FirstName, Фамилия = a.LastName })
                    .ToList();
            }
        }

        private void btnShowPublishers_Click(object sender, EventArgs e)
        {
            using (var db = new Library2Entities())
            {
                dgvData.DataSource = db.Publisher
                    .Select(p => 
                    new { p.Id, Название = p.PublisherName, Адрес = p.Address })
                    .ToList();
            }
        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text)
                || cmbAuthor.SelectedValue == null
                || cmbPublisher.SelectedValue == null)
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            using (var db = new Library2Entities())
            {
                var newBook = new Book
                {
                    Title = txtTitle.Text,
                    Pages = int.Parse(txtPages.Text),
                    Price = (int?)decimal.Parse(txtPrice.Text),
                    IdAuthor = (int)cmbAuthor.SelectedValue,
                    IdPublisher = (int)cmbPublisher.SelectedValue
                };

                db.Book.Add(newBook);
                db.SaveChanges();
            }

            MessageBox.Show("Книга добавлена!");
            btnShowBooks_Click(null, null);
            txtTitle.Clear();
            txtPages.Clear();
            txtPrice.Clear();
        }

        private void btnAddAuthor_Click(object sender, EventArgs e)
        {
            using (var db = new Library2Entities())
            {
                db.Author.Add(new Author
                {
                    FirstName = txtAuthorFirst.Text,
                    LastName = txtAuthorLast.Text
                });
                db.SaveChanges();
            }

            LoadComboBoxes();
            btnShowAuthors_Click(null, null);
            txtAuthorFirst.Clear();
            txtAuthorLast.Clear();
        }

        private void btnAddPublisher_Click(object sender, EventArgs e)
        {
            using (var db = new Library2Entities())
            {
                db.Publisher.Add(new Publisher
                {
                    PublisherName = txtPubName.Text,
                    Address = txtPubAddress.Text
                });
                db.SaveChanges();
            }

            LoadComboBoxes();
            btnShowPublishers_Click(null, null);
            txtPubName.Clear();
            txtPubAddress.Clear();
        }
    }
}
