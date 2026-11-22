#nullable enable

namespace Generated.Entities
{
    public class OrderEntity
    {
        [global::System.ComponentModel.DataAnnotations.Schema.Column("OrderId")] 
        public int OrderId { get; set; }
        [global::System.ComponentModel.DataAnnotations.Schema.Column("Name")] 
        public string? Name { get; set; }
    }
}
