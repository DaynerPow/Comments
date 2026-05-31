using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Comments.Entities;
using Comments;
using Comments.Services;

namespace Comments.Repo
{
    public class CommentRepository
    {
        ConnectionDatabaseService connector = null; 

        public CommentRepository()
        {
            this.connector = new ConnectionDatabaseService("Comments", "root", "root");
        }

        public bool create(Comment newComment)
        {
            string query =
                "INSERT INTO `comments`(`authorName`, `text`, `rating`)" +
                "VALUES (@authorName, @text, @rating)";

            using (MySqlConnection connection = this.connector.getConnection())
            {
                MySqlCommand command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@authorName", newComment.AuthorName);
                command.Parameters.AddWithValue("@text", newComment.Text);
                command.Parameters.AddWithValue("@rating", newComment.Rating);

                connection.Open();

                return command.ExecuteNonQuery() == 1;
            }
        }

        public List<Comment> getAll()
        {
            List<Comment> comments = new List<Comment>();
            string query = "SELECT * FROM comments ORDER BY createdAt DESC";

            using (MySqlConnection connection = this.connector.getConnection())
            {
                MySqlCommand command = new MySqlCommand(query, connection);

                connection.Open();

                MySqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Comment comment = new Comment(
                        Convert.ToInt32(reader["id"]),
                        reader["authorName"].ToString(),
                        reader["text"].ToString(),
                        Convert.ToInt32(reader["rating"]),
                        Convert.ToDateTime(reader["createdAt"])
                    );

                    comments.Add(comment);
                }
            }
            return comments;
        }

        public bool delete(int id)
        {
            string query = "DELETE FROM comments WHERE id = @id";

            using (MySqlConnection connection = this.connector.getConnection())
            {
                MySqlCommand command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@id", id);

                connection.Open();

                return command.ExecuteNonQuery() == 1;
            }
        }
    }
}
