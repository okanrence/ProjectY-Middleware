using System;
namespace ProjectY.Middleware.Processors.StatementProcesor
{
    public class StatementServiceSettings
    {
        public string BaseAddress { get; set; }
        public string AppId { get; set; }
        public string AppKey { get; set; }
        public string GetStatementPath { get; set; }
        public string SendStatementPath { get; set; }
        public int Timeout { get; set; }
    }
}
