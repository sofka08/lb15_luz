using System;
using System.Windows.Forms;

namespace lb15_luz
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            // 1. создание нового объекта класса Book
            Book myBook = new Book();

            // 2. считываем название 
            // если пользователь ничего не ввел, поле title останется "Неизвестно"
            if (!string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                myBook.title = txtTitle.Text;
            }

            // 3. считываем количество страниц
            int.TryParse(txtPages.Text, out myBook.pages);

            // 4. вызов метода GetInfo() и вывод результата в общее текстовое поле
            txtLog.AppendText(myBook.GetInfo() + Environment.NewLine);

            // очищение поля ввода для следующей книги
            txtTitle.Clear();
            txtPages.Clear();
            txtTitle.Focus(); // ставим курсор обратно на название
        }
    }
}
