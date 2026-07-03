using System;
namespace JeevanSetu.Domain.Common
{
    public abstract class BaseEntity
    {
        public Guid Id { get; protected set; } = Guid.NewGuid();
        public DateTime CreatedOn { get; private set; } = DateTime.UtcNow;
        public string CreatedBy { get; private set; } = "system";
        public DateTime UpdatedOn { get; private set; } = DateTime.UtcNow;
        public string UpdatedBy { get; private set; } = "system";
        public bool IsActive { get; private set; } = true;
        public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

        public void Activate() => IsActive = true;

        public void Deactivate() => IsActive = false;

        public void SetAudit(string userId)
        {
            UpdatedOn = DateTime.UtcNow;
            UpdatedBy = string.IsNullOrWhiteSpace(userId) ? UpdatedBy : userId;
        }

        public void SetCreatedBy(string userId)
        {
            CreatedBy = string.IsNullOrWhiteSpace(userId) ? CreatedBy : userId;
            UpdatedBy = CreatedBy;
        }
    }
}
