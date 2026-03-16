using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Order_Management.Data
{
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
       public int UserID { get;set; }
       public string UserName { get;set; } = string.Empty;
        public string Password { get;set; } = string.Empty;

    }
}
