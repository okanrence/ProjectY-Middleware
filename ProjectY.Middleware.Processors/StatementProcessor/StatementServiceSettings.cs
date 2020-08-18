using System;
namespace ProjectY.Middleware.Processors.StatementProcessor
{
    public class StatementServiceSettings
    {
        public string BaseAddress { get; set; }
        public string AppId { get; set; }
        public string AppKey { get; set; }
        public string GetStatementPath { get; set; }
        public string SendStatementPath { get; set; }
        public string GetTranDetailsPath { get; set; }
        public string PdfStatement { get; set; }
        public int Timeout { get; set; }
    }
}
