namespace M365AuditListener.Models
{
    public class AuditTriggerContent
    {
        public string TenantId { get; set; }
        public string ClientId { get; set; }
        public string ContentType { get; set; }
        public string ContentId { get; set; }
        public string ContentUri { get; set; }
        public DateTimeOffset ContentCreated { get; set; }
        public DateTimeOffset ContentExpiration { get; set; }
    }
}