namespace ContactsApi.Models;

public class Contact
{

public required Guid Id { get; set; }
public required string FirstName { get; set; }
public required string LastName { get; set; }
public required string PhoneNumber { get; set; }
public string Email { get; set;}
public string Address { get; set;}
public required DateTime CreatedAt { get; set; }
public required DateTime UpdatedAt { get; set; }

}