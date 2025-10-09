namespace Alvaro.MultiDatabase.Server.DTOs
{
    public class OrganizacionDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public bool Deleted { get; set; }
    }
}