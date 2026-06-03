using Comments.Entities;
using Comments.Repo;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Comments
{
    public partial class Form1 : Form
    {
        private CommentRepository repository = new CommentRepository();

        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                LoadComments();
            }
            catch (Exception ex)
            {
                DialogResult result = MessageBox.Show("Не вдалося підключитися до бази даних.\n\n" + ex.Message + "\n\nПродовжити роботу без бази?","Помилка підключення",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.No)
                {
                    Close(); 
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string author = txtAuthor.Text.Trim();
            string text = txtText.Text.Trim();
            int rating = Convert.ToInt32(numRating.Value);

            if (author == "" || text == "")
            {
                MessageBox.Show("Заповніть ім'я та коментар");
                return;
            }

            Comment newComment = new Comment(author, text, rating);
            repository.create(newComment);

            txtText.Clear();
            if (!chkRememberName.Checked)
                txtAuthor.Clear();

            LoadComments();
        }

        private void LoadComments()
        {
            flowComments.Controls.Clear();
            List<Comment> comments = repository.getAll();

            foreach (Comment comment in comments)
            {
                flowComments.Controls.Add(CreateCommentCard(comment));
            }
        }

        private Panel CreateCommentCard(Comment comment)
        {
            Panel card = new Panel();
            card.Width = flowComments.Width - 30;
            card.AutoSize = true;
            card.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            card.MinimumSize = new Size(flowComments.Width - 30, 110);
            card.BorderStyle = BorderStyle.FixedSingle;
            card.Margin = new Padding(5);
            card.BackColor = Color.White;

            Label lblAuthor = new Label();
            lblAuthor.Text = comment.AuthorName + "   " + new string('★', comment.Rating) + " (" + comment.Rating + ")";
            lblAuthor.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblAuthor.Location = new Point(8, 8);
            lblAuthor.AutoSize = true;

            Label lblText = new Label();
            lblText.Text = comment.Text;
            lblText.Location = new Point(8, 32);
            lblText.MaximumSize = new Size(card.Width - 20, 0);
            lblText.AutoSize = true;

            Label lblDate = new Label();
            lblDate.Text = comment.CreatedAt.ToString("yyyy-MM-dd HH:mm");
            lblDate.ForeColor = Color.Gray;
            lblDate.Location = new Point(8, 80);
            lblDate.AutoSize = true;

            Button btnDelete = new Button();
            btnDelete.Text = "Видалити";
            btnDelete.Location = new Point(card.Width - 90, 78);
            btnDelete.Width = 80;
            btnDelete.Click += (s, ev) =>
            {
                repository.delete(comment.Id);
                LoadComments();
            };

            card.Controls.Add(lblAuthor);
            card.Controls.Add(lblText);
            card.Controls.Add(lblDate);
            card.Controls.Add(btnDelete);

            return card;
        }

        private void txtAuthor_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
