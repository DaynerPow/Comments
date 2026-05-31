using System;

namespace Comments.Entities
{
    public class Comment
    {
        public int Id { get; private set; }
        public string AuthorName { get; set; }
        public string Text { get; set; }
        public int Rating { get; set; }
        public DateTime CreatedAt { get; set; }

        public Comment(string authorName, string text, int rating)
        {
            this.AuthorName = authorName;
            this.Text = text;
            this.Rating = rating;
        }

        public Comment(int id, string authorName, string text, int rating, DateTime createdAt)
        {
            this.Id = id;
            this.AuthorName = authorName;
            this.Text = text;
            this.Rating = rating;
            this.CreatedAt = createdAt;
        }
    }
}
