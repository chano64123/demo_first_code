using Infrastructure.Persistence.SqlServer.Credentials;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;

namespace Infrastructure.Persistence.SqlServer.Context;
public class DapperDbContext {
    private readonly string _connectionDemoDb;

    public DapperDbContext(IOptions<SqlServerCredentials> databaseCredentials) {
        _connectionDemoDb = databaseCredentials.Value.DemoFirstCode.ConnectionString;
    }

    public IDbConnection CreateConnectionCertificates() => new SqlConnection(_connectionDemoDb);
}
