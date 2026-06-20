public class Journal
{
    private string _nameOfJournal;
    private int _yearOfFounding;
    private string _description;
    private int _phoneNumber;
    private string _email;

    public string NameOfJournal
    {
        get { return _nameOfJournal; }
        set { _nameOfJournal = value; }
    }

    public int YearOfFounding
    {
        get { return _yearOfFounding; }
        set { _yearOfFounding = value; }
    }
    
    private string Description
    {
        get { return _description; }
        set { _yearOfFounding = value }
    }

    private int PhoneNumber
    {
        get { return _phoneNumber; }
        set { _phoneNumber = value; }
    }

    private string Email {
        get { return _email; }
        set { _email = value; }
    }

    public Journal (string nameOfJournal, int yearOfFounding, string description,
        int phoneNumber, string email)
    {
        NameOfJournal = nameOfJournal;
        YearOfFounding = yearOfFounding;
        Description = description;
        PhoneNumber = phoneNumber;
        Email = email; 
    }

    class Program
    {
        static void Main()
        {

        }
    }

}
