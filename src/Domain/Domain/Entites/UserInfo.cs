namespace Domain.Entities;

public class UserInfo
{
    public string FirstName { get; set; }
    public string MiddleName { get; set; }
    public string LastName { get; set; }
    public int Age { get; set; }
    public decimal Money { get; set; }
    public bool IsActive { get; set; }
    public DateTime BornDate { get; set; } 
    
    public UserInfo(string firstName, string middleName, string lastName,
        int age, decimal money, bool isActive, DateTime bornDate)
    {
        FirstName = firstName;
        MiddleName = middleName;
        LastName = lastName;
        Age = age;
        Money = money;
        IsActive = isActive;
        BornDate = bornDate;
    }
    
}