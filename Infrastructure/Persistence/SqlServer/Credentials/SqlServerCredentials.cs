using System.ComponentModel.DataAnnotations;

namespace Infrastructure.Persistence.SqlServer.Credentials;
public class SqlServerCredentials {
    public const string SectionName = "Credentials:SqlServer";

    [Required]
    public SqlServerCredential DemoFirstCode { get; set; } = new();
}

public class SqlServerCredential {
    [Required]
    public string ConnectionString { get; set; } = string.Empty;
    [Required]
    public string DatabaseName { get; set; } = string.Empty;
}
