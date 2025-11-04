using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatingApp.DAL.Entities
{
    [Table("app_users")]
    public class User
    {
        [Key]
        [Column("id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [Column("name", TypeName = "varchar(100)")]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [Column("password_hash", TypeName = "varbinary(255)")]
        public required byte[] PasswordHash { get; set; }

        [Required]
        [Column("password_salt", TypeName = "varbinary(255)")]
        public required byte[] PasswordSalt { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
