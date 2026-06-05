using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wompi.Models
{
    [Table("usuario")]
    public class Usuario
    {
        [Key]
        [Column("usuario_id")]
        [Display(Name = "ID Usuario")]
        public int UsuarioId { get; set; }

        [Required]
        [Column("rol_id")]
        [Display(Name = "Rol")]
        public int RolId { get; set; }

        [Column("cliente_id")]
        [Display(Name = "Cliente")]
        public int? ClienteId { get; set; }

        [Required(ErrorMessage = "El nombre de usuario es obligatorio")]
        [StringLength(50)]
        [Column("nombre_usuario")]
        [Display(Name = "Nombre de Usuario")]
        public string NombreUsuario { get; set; }

        [Required(ErrorMessage = "La clave es obligatoria")]
        [StringLength(256)]
        [Column("password_hash")]
        [Display(Name = "Hash Clave")]
        public string PasswordHash { get; set; }

        [Required(ErrorMessage = "El correo electronico es obligatorio")]
        [StringLength(100)]
        [EmailAddress(ErrorMessage = "Correo electronico inv�lido")]
        [Column("email")]
        [Display(Name = "Correo electronico")]
        public string Email { get; set; }

        [Required]
        [Column("activo")]
        [Display(Name = "Activo")]
        public bool Activo { get; set; } = true;

        [Required]
        [Column("fecha_creacion")]
        [Display(Name = "Fecha Creación")]
        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        [Column("ultimo_acceso")]
        [Display(Name = "Último Acceso")]
        public DateTime? UltimoAcceso { get; set; }

        // Relaciones
        [ForeignKey("RolId")]
        public virtual Rol Rol { get; set; }

        [ForeignKey("ClienteId")]
        public virtual Cliente Cliente { get; set; }

        public virtual ICollection<AuditoriaAcceso> LogsAuditoria { get; set; } = new HashSet<AuditoriaAcceso>();
    }
}


