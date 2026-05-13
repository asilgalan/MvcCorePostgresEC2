using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MvcCorePostgresEC2.Models
{

    [Table(name:"DEPT")]
    public class Departamento
    {

        [Key]
        [Column("DEPT_NO")]
        public int Id { get; set; }

        [Column("DNOMBRE")]
        public string Dnombre { get; set; }


        [Column("LOC")]
        public string Localidad {  get; set; }

    }
}
