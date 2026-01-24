namespace Panjab_HCB.DTOs;

public class SlotmasterDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    
}

public class CreateSlotmasterDto
{
    public string Name { get; set; } = null!;
    
}

public class UpdateSlotmasterDto
{
    public string Name { get; set; } = null!;
    
}
