using Dapper;
using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.DAO
{
    public class DocumentDAO : BaseConnection, IDocumentDAO
    {
        public DocumentDAO(IDbConnection connection) : base(connection)
        {

        }

        public async Task Add(Document document)
        {
            var query = @"INSERT INTO Documents
                           (path,
                            [type],Note,
                            reference,
                            IdNumber,
                            IssuanceDate,
                            ExpiryDate,UserId,DateCreated)
                          VALUES
                            (@path,
                             @Type,@Note,
                             @Reference,
                             @IdNumber,
                             @IssuanceDate,
                            @ExpiryDate,@UserId,@DateCreated)";
            await _dbConnection.ExecuteAsync(query, document, UnitOfWorkSession?.GetDbTransaction());
        }

        public async Task<Document> Find(string reference)
        {
            return await _dbConnection.QueryFirstOrDefaultAsync<Document>(@"SELECT * FROM Documents WHERE reference = @reference",
                new { reference });
        }

        public async Task<Document> Find(long userId, DocumentType documentType)
        {
            var result = await _dbConnection.QueryFirstOrDefaultAsync<Document>(@"select * from Documents where userId = @UserId and type = @documentType",
                new { userId, documentType });
            return result;


        }
        public async Task<bool> HasDocument(long userId, DocumentType documentType)
        {
            var result = await _dbConnection.QueryFirstOrDefaultAsync<int>(@"select count(*) from Documents where userId = @UserId and type = @documentType",
                new { userId, documentType });
            return result != 0;

        }

        public async Task Update(Document document)
        {
            var query = @"UPDATE Documents
                          SET  Path = @Path,
                               note = @Note,
                               [IdNumber] = @IdNumber,
                               [IssuanceDate] = @IssuanceDate,
                               [ExpiryDate] = @ExpiryDate

                          WHERE id = @Id";
            await _dbConnection.ExecuteAsync(query, document, UnitOfWorkSession?.GetDbTransaction());
        }
    }
}
