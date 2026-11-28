using System.Collections.Generic;

public class Video
{
    public string _title = "";
    public string _author = "";
    public int _length = 0;
    public List<Comment> _comments = new List<Comment>();

    public Video()
    {
    }

    public void AddComment(Comment comment)
    {
        _comments.Add(comment);
    }

    public int GetCommentCount()
    {
        return _comments.Count;
    }
}