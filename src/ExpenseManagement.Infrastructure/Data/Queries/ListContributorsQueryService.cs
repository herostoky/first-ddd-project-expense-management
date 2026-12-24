using ExpenseManagement.UseCases.Contributors;
using ExpenseManagement.UseCases.Contributors.List;

namespace ExpenseManagement.Infrastructure.Data.Queries;

// DEPRECATED — reference-only template scaffolding (see the Contributor aggregate).
[Obsolete("Reference-only template scaffolding; not part of the expense domain. Do not build on it.")]
public class ListContributorsQueryService(AppDbContext _db) : IListContributorsQueryService
{
  // You can use EF, Dapper, SqlClient, etc. for queries -
  // this is just an example

  public async Task<IEnumerable<ContributorDTO>> ListAsync()
  {
    // NOTE: This will fail if testing with EF InMemory provider!
    var result = await _db.Database.SqlQuery<ContributorDTO>(
      $"SELECT Id, Name, PhoneNumber_Number AS PhoneNumber FROM Contributors") // don't fetch other big columns
      .ToListAsync();

    return result;
  }
}
