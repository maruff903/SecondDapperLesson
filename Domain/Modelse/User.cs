namespace Domain.Modelse;

public class User
{
    public int UserId{get;set;}
    public string Username{get;set;}=null!;
    public string Email{get;set;}="";
    public string FullName{get;set;}="";
    public DateTime RegistrationDate{get;set;}
}
