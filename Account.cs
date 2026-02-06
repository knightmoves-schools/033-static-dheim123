namespace knightmoves;

public class Account 
{
    public static string Name;

    static Account()
    {
        Name = "Main Account";
    }

    public static string ChangeName(string newName)
    {
        Name = newName;
        return Name;
    }
}


