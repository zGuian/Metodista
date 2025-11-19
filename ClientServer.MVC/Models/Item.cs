using ClientServer.MVC.DAO;
using ClientServer.MVC.Interfaces;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClientServer.MVC.Models
{
    public class Item
    {
        [Key, Column("COL_ID")]
        public int Id { get; set; }

        [Column("COL_NAME")]
        public string Name { get; set; } = string.Empty;

        [Column("COL_DESCRIPTION")]
        public string? Description { get; set; }

        [Column("COL_QUANTITY")]
        public int Quantity { get; set; }

        public Item() { }
        public Item(int id, string name, string? description, int quantity)
        {
            Id = id;
            Name = name;
            Description = description;
            Quantity = quantity;
        }
    }
}
