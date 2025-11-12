namespace Media
{
    public abstract class Media
    {
    public string Title { get; set; } = "Not Defined";
    int _year = 0;
    int Year
    {
        get { return _year; }
        set
        {
            if (value < 0) Console.WriteLine("Year menfi ola bilmez!");
        }
    }

        public abstract void DisplayInfo();
        public Media(string title, int year) 
        {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty.");

        this.Title = title;
        this.Year = year; 
        }
    }
}