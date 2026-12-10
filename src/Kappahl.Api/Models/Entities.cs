namespace Kappahl.Api.Models;

public enum Role { Butikspersonal, Samordnare, Admin }
public enum Brand { Kappahl, Newbie }
public enum Condition { A, B, C }
public enum GarmentStatus { TillSalu, Salt }

public class Store 
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string City { get; set; } = "";
}

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public Role Role { get; set; }
    public int? StoreId { get; set; }          // null för samordnare och admin
    public Store? Store { get; set; }
    public bool IsActive { get; set; } = true;
}

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal BasePrice { get; set; }     // grundpris
    public int? UpdatedByUserId { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class Submission
{
    public int Id { get; set; }
    public int StoreId { get; set; }
    public int RegisteredByUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<Garment> Garments { get; set; } = new();
}

public class Garment
{
    public int Id { get; set; }
    public string Number { get; set; } = "";   // plaggnummer på prislappen
    public int SubmissionId { get; set; }
    public int StoreId { get; set; }
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    public Brand Brand { get; set; }
    public string Size { get; set; } = "";
    public Condition Condition { get; set; }
    public decimal SuggestedPrice { get; set; } // sparas vid registrering
    public decimal Price { get; set; }
    public string? PriceComment { get; set; }   // krävs om Price skiljer sig
    public GarmentStatus Status { get; set; } = GarmentStatus.TillSalu;
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    public DateTime? SoldAt { get; set; }
}

public class ChangeLog
{
    public int Id { get; set; }
    public int GarmentId { get; set; }
    public int UserId { get; set; }
    public string Field { get; set; } = "";
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}