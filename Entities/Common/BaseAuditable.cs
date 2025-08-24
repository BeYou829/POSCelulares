namespace POSCelulares.Entities.Common
{
    public class BaseAuditable
    {
        public int Id { get; set; }
        public DateTime CreatedAt => DateTime.Now;
        public bool IsActive { get; set; } = true;
    }
}
