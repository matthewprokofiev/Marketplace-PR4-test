namespace Marketplace.API.Entities;

public partial class Role
{
    public int ID { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<AppUser> AppUsers { get; set; } = new List<AppUser>();
}
