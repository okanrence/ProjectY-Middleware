using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.DAO
{
    public interface ISecretQuestionDAO : IBaseConnection
    {
        Task<SecretQuestion> Find(long Id);
        Task<IEnumerable<SecretQuestion>> FindByUserId(long userId);
        Task<SecretQuestion> FindByQuestionReference(string QuestionReference);
        Task<long> Add(SecretQuestion securityQuestion);
        Task AddMany(IEnumerable<SecretQuestion> securityQuestions);
        Task Delete(long userId);

    }

}
