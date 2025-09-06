namespace ThriveraAPI.Models
{
    public class Menu
    {
        public class MenuItem
        {
            public string Name { get; set; } = "";
            public string Icon { get; set; } = "";
            public string? Path { get; set; }
            public List<MenuItem>? Children { get; set; }
        }
    }
}
