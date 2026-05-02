using LibraryCatalog.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryCatalog
{
    public partial class Form1 : Form
    {
        private List<Book> books = new List<Book>();

        public Form1()
        {
            InitializeComponent();

            Book defaultBook = new Book();
            books.Add(defaultBook);
            lstBooks.Items.Add($"{defaultBook.Title} - {defaultBook.ISBN}");
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
            {
                string isbn = txtISBN.Text;
                string title = txtTitle.Text;
                string author = txtAuthor.Text;

                if (string.IsNullOrWhiteSpace(isbn) ||
                    string.IsNullOrWhiteSpace(title) ||
                    string.IsNullOrWhiteSpace(author))
                {
                    MessageBox.Show("ISBN, Title, and Author are required!");
                    return;
                }

                Book newBook;

                if (string.IsNullOrWhiteSpace(txtYear.Text) &&
                    string.IsNullOrWhiteSpace(txtCopies.Text))
                {
                    newBook = new Book(isbn, title, author);
                }
                else
                {
                    int year, copies;

                    if (!int.TryParse(txtYear.Text, out year) ||
                        !int.TryParse(txtCopies.Text, out copies))
                    {
                        MessageBox.Show("Invalid Year or Copies!");
                        return;
                    }

                    newBook = new Book(isbn, title, author, year, copies);
                }

                books.Add(newBook);
                lstBooks.Items.Add($"{newBook.Title} - {newBook.ISBN}");

                ClearFields();
            }

        private void lstBooks_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = lstBooks.SelectedIndex;

            if (index >= 0)
            {
                Book selected = books[index];
                txtDetails.Text = selected.GetDetails();
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            int index = lstBooks.SelectedIndex;

            if (index >= 0)
            {
                Book selected = books[index];
                selected.ReturnCopy();

                txtDetails.Text = selected.GetDetails();
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            int index = lstBooks.SelectedIndex;

            if (index >= 0)
            {
                books.RemoveAt(index);
                lstBooks.Items.RemoveAt(index);
                txtDetails.Clear();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {   
         ClearFields();
        }

        private void ClearFields()
        {
            txtISBN.Clear();
            txtTitle.Clear();
            txtAuthor.Clear();
            txtYear.Clear();
            txtCopies.Clear();
            txtISBN.Focus();
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            int index = lstBooks.SelectedIndex;

            if (index >= 0)
            {
                Book selected = books[index];

                if (!selected.BorrowCopy())
                {
                    MessageBox.Show("No copies available!");
                }

                txtDetails.Text = selected.GetDetails();
            }
        }

        private void btnReturn_Click_1(object sender, EventArgs e)
        {

        }
    }
    }

