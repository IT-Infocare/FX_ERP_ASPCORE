using Dapper;
using Microsoft.Data.SqlClient;
using SimpleBankReceiptApp.Domain;
using SimpleBankReceiptApp.Domain.Models;
using SimpleBankReceiptApp.Domain.Accounts;
using System.Data;


namespace WebAPI.Data
{
    public class BankReceiptRepository
    {
        private readonly string _connectionString;

        public BankReceiptRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? throw new ArgumentNullException("Connection string not found");
        }

        // Get all profit centres
        public async Task<IEnumerable<ProfitCentre>> GetProfitCentresAsync(int compCode)
        {
            using var connection = new SqlConnection(_connectionString);
            // Querying AD_PROFIT_CENTRE directly as requested
            var sql = "SELECT PF_ID as PfId, PF_CODE as PfCode, PF_NAME as PfName FROM AD_PROFIT_CENTRE";
            return await connection.QueryAsync<ProfitCentre>(sql);
        }

        // Get all analysis codes
        public async Task<IEnumerable<AnalysisCode>> GetAnalysisCodesAsync(int compCode)
        {
            using var connection = new SqlConnection(_connectionString);
            var parameters = new DynamicParameters();
            parameters.Add("@I_COMP_CODE", compCode);
            return await connection.QueryAsync<AnalysisCode>("SP_AC_GET_ANALYSISCODES", parameters, commandType: CommandType.StoredProcedure);
        }

        // Get all accounts
        public async Task<IEnumerable<Account>> GetAccountsAsync(string acType, int compCode)
        {
            using var connection = new SqlConnection(_connectionString);
            var parameters = new DynamicParameters();
            parameters.Add("@I_CH_AC_TYPE", acType);
            parameters.Add("@I_COMP_CODE", compCode);
            
            return await connection.QueryAsync<Account>("SP_AC_GET_ACCOUNTCODES", parameters, commandType: CommandType.StoredProcedure);
        }
        public async Task<IEnumerable<Account>> GetGridAccountsAsync(int compCode)
        {
            using var connection = new SqlConnection(_connectionString);
            var parameters = new DynamicParameters();
            parameters.Add("@I_COMP_CODE", compCode);
            return await connection.QueryAsync<Account>("[SP_AC_GET_ALLACCOUNTCODES1]", parameters, commandType: CommandType.StoredProcedure);
        }
        
        // Create new bank receipt transaction
        public async Task<int> CreateTransactionAsync(BankReceiptHead head, List<BankReceiptDetail> details)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            using var transaction = connection.BeginTransaction();

            try
            {
                var headId = await connection.ExecuteScalarAsync<int>(
           "sp_InsertBankReceiptHead",
           new
           {
               @VchNo = head.VchNo,
               @Date = head.Date,
               @AcCode = head.AcCode,
               @ChqNo = head.ChqNo,
               @ChqDate = head.ChqDate,
               @DraweeBank = head.DraweeBank,
               @Narration = head.Narration,
               @DrAmount = head.DrAmount,
               CrAmount = head.CrAmount,
               @IsConfirm = 0,
               @DocPath = head.DocPath
           },
           transaction: transaction,
           commandType: CommandType.StoredProcedure
       );
                /*
                // Insert Head
                var headSql = @"
                    INSERT INTO AC_BANKRCPT_HEAD (THT_VCHNO_DISPLAY, THT_DATE, THT_AC_CODE, THT_CHQ_NO, THT_CHQ_DATE, 
                        THT_DR_AMOUNT, THT_CR_AMOUNT, THT_NARRATION, THT_DRAWEE_BANK, THT_VH_ID, COMP_CODE)
                    VALUES (@VchNo, @Date, @AcCode, @ChqNo, @ChqDate, @DrAmount, @CrAmount, @Narration, @DraweeBank, @PfId, @CompCode);
                    SELECT CAST(SCOPE_IDENTITY() as int);";
                
                var headId = await connection.ExecuteScalarAsync<int>(headSql, head, transaction);
                */
                // Insert Details
                //foreach (var detail in details)
                //{
                //    detail.HeadId = headId;
                //    var detailSql = @"
                //        INSERT INTO AC_BANKRCPT_DETAIL (HeadId, ChCode, Narration, DrAmount, CrAmount)
                //        VALUES (@HeadId, @ChCode, @Narration, @DrAmount, @CrAmount)";

                //    await connection.ExecuteAsync(detailSql, detail, transaction);
                //}
                // Insert Details using SP
                foreach (var detail in details)
                {
                    await connection.ExecuteAsync(
                        "sp_InsertBankReceiptDetail",
                        new
                        {
                            ThtId = headId,
                            ChCode = detail.ChCode,
                            Narration = detail.Narration,
                            DrAmount = detail.DrAmount,
                            CrAmount = detail.CrAmount,
                           InvNumb = 0
                        },
                        transaction: transaction,
                        commandType: CommandType.StoredProcedure
                    );
                }
                transaction.Commit();
                return headId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        // Search bank receipt heads
        public async Task<PagedResult<BankReceiptHead>> SearchHeadsAsync(string? searchTerm, int pageNumber, int pageSize)
        {
            await using var connection = new SqlConnection(_connectionString);

            var term = string.IsNullOrWhiteSpace(searchTerm) ? null : searchTerm;

            // Get paged data
            var items = await connection.QueryAsync<BankReceiptHead>(
                "dbo.SearchBankReceiptHeads",
                new { SearchTerm = term, PageNumber = pageNumber, PageSize = pageSize },
                commandType: CommandType.StoredProcedure
            );

            // Get total count
            var totalCount = await connection.ExecuteScalarAsync<int>(
                "dbo.CountBankReceiptHeads",
                new { SearchTerm = term },
                commandType: CommandType.StoredProcedure
            );

            return new PagedResult<BankReceiptHead>
            {
                Data = items.ToList(),
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }
        public async Task<BankReceiptHead?> GetHeadByIdAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = @"
                SELECT 
                    THT_ID as Id,
                    THT_VCHNO_DISPLAY as VchNo,
                    THT_DATE as Date,
                    THT_AC_CODE as AcCode,
                    THT_CHQ_NO as ChqNo,
                    THT_CHQ_DATE as ChqDate,
                    THT_DR_AMOUNT as DrAmount,
                    THT_CR_AMOUNT as CrAmount,
                    THT_NARRATION as Narration,
                    THT_DRAWEE_BANK as DraweeBank,
                    DOC_PATH as DocPath,
                    THT_VH_ID as f,
                    IS_DELETED as IsDeleted,
                    COMP_CODE as CompCode,[THT_PF_ID]  as PfId
                FROM AC_BANKRCPT_HEAD WHERE THT_ID = @Id";
            return await connection.QueryFirstOrDefaultAsync<BankReceiptHead>(sql, new { Id = id });
        }

        // Get bank receipt details by head ID
        public async Task<IEnumerable<BankReceiptDetail>> GetDetailsByHeadIdAsync(int hId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                var sql = @"
            SELECT 
            [TDT_ID] AS Id,
            [TDT_THT_ID] AS HeadId,
            [TDT_CH_CODE] AS ChCode,
            [TDT_NARRATION] AS Narration,
            [TDT_DR_AMOUNT] AS DrAmount,
            [TDT_CR_AMOUNT] AS CrAmount,
            [TDT_AM_ID] AS AmId
        FROM AC_BANKRCPT_DETAIL
        WHERE TDT_THT_ID = @Id";
                return await connection.QueryAsync<BankReceiptDetail>(sql, new { Id = hId });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex); // or use logger
                throw;
            }
        }

        // Update bank receipt transaction
        public async Task UpdateTransactionAsync(BankReceiptHead head, List<BankReceiptDetail> details)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            using var transaction = connection.BeginTransaction();

            try
            {
                // Update Head
                var headSql = @"
                    UPDATE AC_BANKRCPT_HEAD 
                    SET THT_VCHNO_DISPLAY = @VchNo, THT_DATE = @Date, THT_AC_CODE = @AcCode, THT_CHQ_NO = @ChqNo, 
                        THT_CHQ_DATE = @ChqDate, THT_DR_AMOUNT = @DrAmount, THT_CR_AMOUNT = @CrAmount, 
                        THT_NARRATION = @Narration, THT_DRAWEE_BANK = @DraweeBank, THT_VH_ID = @PfId, COMP_CODE = @CompCode
                    WHERE THT_ID = @Id";
                
                await connection.ExecuteAsync(headSql, head, transaction);

                // Delete existing details
                var deleteSql = "DELETE FROM AC_BANKRCPT_DETAIL WHERE HeadId = @HeadId";
                await connection.ExecuteAsync(deleteSql, new { HeadId = head.Id }, transaction);

                // Insert new details
                foreach (var detail in details)
                {
                    detail.HeadId = head.Id;
                    var detailSql = @"
                        INSERT INTO AC_BANKRCPT_DETAIL (HeadId, ChCode, Narration, DrAmount, CrAmount)
                        VALUES (@HeadId, @ChCode, @Narration, @DrAmount, @CrAmount)";
                    
                    await connection.ExecuteAsync(detailSql, detail, transaction);
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        // Confirm bank receipt
        public async Task ConfirmAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = "UPDATE AC_BANKRCPT_HEAD SET IS_DELETED = 0 WHERE THT_ID = @Id";
            await connection.ExecuteAsync(sql, new { Id = id });
        }

        // Get paged bank receipts
        // Get paged bank receipts
        // Get paged bank receipts using Stored Procedure
        public async Task<PagedResult<BankReceiptHead>> GetPagedAsync(GridParams gridParams)
        {
            using var connection = new SqlConnection(_connectionString);
            var parameters = new DynamicParameters();
            parameters.Add("@PageNumber", gridParams.PageNumber);
            parameters.Add("@PageSize", gridParams.PageSize);
            parameters.Add("@SortColumn", gridParams.SortColumn);
            parameters.Add("@SortDirection", gridParams.SortDirection);
            parameters.Add("@SearchTerm", gridParams.SearchTerm);

            // The SP returns two result sets: Data and TotalCount
            using var multi = await connection.QueryMultipleAsync("SP_AC_BANKRCPT_HEAD_GET_PAGED", parameters, commandType: CommandType.StoredProcedure);
            
            var data = await multi.ReadAsync<BankReceiptHead>();
            var totalCount = await multi.ReadSingleAsync<int>();

            return new PagedResult<BankReceiptHead>
            {
                Data = data.ToList(),
                TotalCount = totalCount,
                PageNumber = gridParams.PageNumber,
                PageSize = gridParams.PageSize
            };
        }
    }
}
