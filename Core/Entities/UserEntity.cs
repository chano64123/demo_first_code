using Core.Entities.Base;

namespace Core.Entities;
public class UserEntity : AuditableEntity {
    public string UserName { get; set; }
}
