using System.Data;

public interface IOutDoorMediaDBConnectionFactory
{
    IDbConnection GetConnection { get; }
}