using EQMS.Domain.Common;
using EQMS.Utility;
using Microsoft.Extensions.Configuration;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace EQMS.Repository.Implementation
{
    public partial class CommonServices
    {
        private readonly string _connectionStr;
        private readonly ILogError _logError;
        private readonly IConfiguration _configuration;

        public CommonServices(IConfiguration configuration, ILogError logError)
        {
            _configuration = configuration;
            _connectionStr = _configuration.GetConnectionString(nameof(Domain.Entities.EQMSDbContext));
            _logError = logError;
        }

        public Task<T> ProcedureCallAsyn<T>(string query, Dictionary<string, string> param = null)
        {
            return ProcedureCallAsyn<T>(_connectionStr, query, param);
        }

        public Task<T> PreExecuteProcedureCallAsyn<T>(string query, Dictionary<string, string> param = null)
        {
            return PreExecuteProcedureCallAsyn<T>(_connectionStr, query, param);
        }

        public DataRow GetDataRow(string query, Dictionary<string, string> param = null)
        {
            return GetDataRow(_connectionStr, query, param);
        }

        public DataSet GetDataSet(string query, Dictionary<string, string> param)
        {
            return GetDataSet(_connectionStr, query, param);
        }

        public DataTable GetDataTable(string query, Dictionary<string, string> param = null)
        {
            return GetDataTable(_connectionStr, query, param);
        }

        public Task<DataTable> GetDataTableAsyn(string query, Dictionary<string, string> param = null)
        {
            return GetDataTableAsyn(_connectionStr, query, param);
        }

        public Task<DataSet> GetDataSetAsyn(string query, Dictionary<string, string> param)
        {
            return GetDataSetAsyn(_connectionStr, query, param);
        }

        public Task<DataRow> GetDataRowAsyn(string query, Dictionary<string, string> param = null)
        {
            return GetDataRowAsyn(_connectionStr, query, param);
        }

        public Task<bool> SaveChangesAsyn(List<QueryPattern> queryPatterns)
        {
            return SaveChangesAsyn(_connectionStr, queryPatterns);
        }

        public T GetMaxNumNonParaQuery<T>(string query)
        {
            return GetMaxNumNonParaQuery<T>(_connectionStr, query);
        }

        public int GetLastId(string table, string column)
        {
            var sql = string.Format("SELECT NVL(MAX({0}),0) {0} FROM {1}", column, table);
            return GetMaxNumNonParaQuery<int>(sql);
        }

        public T GetMaximumNumber<T>(string query, Dictionary<string, string> param)
        {
            return GetMaximumNumber<T>(_connectionStr, query, param);
        }

        public bool SaveChanges(List<QueryPattern> queryPatterns)
        {
            return SaveChanges(_connectionStr, queryPatterns);
        }

        public Task<T> GetMaxNumNonParaQueryAsyn<T>(string query)
        {
            return GetMaxNumNonParaQueryAsyn<T>(_connectionStr, query);
        }

        public Task<T> GetMaximumNumberAsyn<T>(string query, Dictionary<string, string> param)
        {
            return GetMaximumNumberAsyn<T>(_connectionStr, query, param);
        }

        public async Task<int> InsertBulk(string query, int numRecords, Dictionary<string, string[]> param = null)
        {
            OracleConnection ocnn = new OracleConnection(_connectionStr);

            ocnn.Open();
            OracleCommand cmd = ocnn.CreateCommand();
            cmd.CommandText = query;
            cmd.CommandType = CommandType.Text;
            cmd.BindByName = true;

            // set bind by name true for bulk
            cmd.ArrayBindCount = numRecords;

            if (param != null && param.Count > 0)
            {
                foreach (var item in param)
                {
                    cmd.Parameters.Add(item.Key, item.Value);
                }
            }

            int result = await cmd.ExecuteNonQueryAsync();
            ocnn.Close();
            return result;
        }

        public Dictionary<string, string[]> AddArrayParameter(string[][] values)
        {
            var parameter = new Dictionary<string, string[]>();
            int i = 1;
            if (values.Length > 0)
            {
                foreach (var data in values)
                {
                    parameter.Add($":param{i}", data);
                    i++;
                }
            }
            return parameter;
        }
    }
}