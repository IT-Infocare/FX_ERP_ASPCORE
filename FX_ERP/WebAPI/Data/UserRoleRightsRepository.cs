using Microsoft.Data.SqlClient;
using SimpleBankReceiptApp.Domain.RoleAssign;
using System.Data;
using WebAPI.Interface;

namespace WebAPI.Data
{
    public class UserRoleRightsRepository : IUserRoleRightsRepository
    {
        private readonly string _connectionString;

        public UserRoleRightsRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new ArgumentNullException("Connection string not found");
        }
        private IDbConnection CreateConnection()
          => new SqlConnection(_connectionString);
        public List<UserRoleRightsDTO> GetUserRights(int roleId, int compCode)
        {
            var list = new List<UserRoleRightsDTO>();

            using var con = CreateConnection();
            using var cmd = con.CreateCommand();

            cmd.CommandText = "SP_GET_USER_RIGHTS";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@I_RR_UR_ID", roleId));
            cmd.Parameters.Add(new SqlParameter("@I_COMPCODE", compCode));

            con.Open();
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new UserRoleRightsDTO
                {
                    RR_ID = reader.IsDBNull(0) ? 0 : reader.GetInt32(0),
                    UM_ID = reader.IsDBNull(1) ? 0 : reader.GetInt32(1),
                    UM_SHORT_DESC = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                    MF_ID = reader.IsDBNull(3) ? 0 : reader.GetInt32(3),
                   MF_NAME = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),

                    TR_ACCESS = reader.IsDBNull(6) ? "False" : reader.GetString(6),
                    TR_ALLOW_ADD = reader.IsDBNull(7) ? "False" : reader.GetString(7),
                    TR_ALLOW_EDIT = reader.IsDBNull(8) ? "False" : reader.GetString(8),
                    TR_ALLOW_DELETE = reader.IsDBNull(9) ? "False" : reader.GetString(9),
                    TR_ALLOW_AUTHORISE = reader.IsDBNull(10) ? "False" : reader.GetString(10),
                    TR_ALLOW_PRINT = reader.IsDBNull(11) ? "False" : reader.GetString(11),
                    TR_ALLOW_POST = reader.IsDBNull(12) ? "False" : reader.GetString(12),
                    TR_ALLOW_ALL = reader.IsDBNull(13) ? "False" : reader.GetString(13)
                });
            }

            return list;
        }
        private int BoolToInt(bool value) => value ? 1 : 0;
        public async Task SaveUserRoleRightsAsync(int roleId, int createdBy, List<UserRoleRightsTypeDTO> rights)
        {
            using var con = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SP_SAVE_ROLE_RIGHTS", con);
            cmd.CommandType = CommandType.StoredProcedure;

            var rightsTable = new DataTable();
            rightsTable.Columns.Add("UM_ID", typeof(int));
            rightsTable.Columns.Add("MF_ID", typeof(int));
            // rightsTable.Columns.Add("MF_ID", typeof(int));
            rightsTable.Columns.Add("RR_ALLOW_ALL", typeof(int));
            rightsTable.Columns.Add("RR_ACCESS", typeof(int));
            rightsTable.Columns.Add("RR_ALLOW_ADD", typeof(int));
            rightsTable.Columns.Add("RR_ALLOW_EDIT", typeof(int));
            rightsTable.Columns.Add("RR_ALLOW_DELETE", typeof(int));
            rightsTable.Columns.Add("RR_ALLOW_AUTHORISE", typeof(int));
            rightsTable.Columns.Add("RR_ALLOW_PRINT", typeof(int));
            rightsTable.Columns.Add("RR_ALLOW_POST", typeof(int));
          

            foreach (var right in rights)
            {
                rightsTable.Rows.Add(
                    right.UM_ID ?? (object)DBNull.Value,
                    right.MF_ID ?? (object)DBNull.Value,
                     right.TR_ALLOW_ALL ? 1 : 0,
                    right.TR_ACCESS ? 1 : 0,
                    right.TR_ALLOW_ADD ? 1 : 0,
                    right.TR_ALLOW_EDIT ? 1 : 0,
                    right.TR_ALLOW_DELETE ? 1 : 0,
                    right.TR_ALLOW_AUTHORISE ? 1 : 0,
                    right.TR_ALLOW_PRINT ? 1 : 0,
                    right.TR_ALLOW_POST ? 1 : 0
                   
                );
            }

            cmd.Parameters.AddWithValue("@I_RR_UR_ID", roleId);
            cmd.Parameters.AddWithValue("@I_CREATED_BY", createdBy);
            cmd.Parameters.Add(new SqlParameter("@Permissions", SqlDbType.Structured)
            {
                TypeName = "dbo.UserRoleRightsType",
                Value = rightsTable
            });

            try
            {
                await con.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
            catch (SqlException ex)
            {
                throw new Exception($"Database Error: {ex.Message} (Line: {ex.LineNumber})", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"Repository Error: {ex.Message}", ex);
            }
        }


        //    public async Task SaveUserRoleRightsAsync( int roleId, int createdBy,   List<UserRoleRightsTypeDTO> rights)
        //    {
        //        using var con = new SqlConnection(_connectionString);
        //        using var cmd = new SqlCommand("SP_SAVE_ROLE_RIGHTS", con);

        //        cmd.CommandType = CommandType.StoredProcedure;

        //        // Create DataTable (TVP)
        //        var rightsTable = new DataTable();
        //        // rightsTable.Columns.Add("RR_ID", typeof(int));
        //        rightsTable.Columns.Add("UM_ID", typeof(int));
        //        rightsTable.Columns.Add("MF_ID", typeof(int));
        //        rightsTable.Columns.Add("RR_ACCESS", typeof(int));
        //        rightsTable.Columns.Add("RR_ALLOW_ADD", typeof(int));
        //        rightsTable.Columns.Add("RR_ALLOW_EDIT", typeof(int));
        //        rightsTable.Columns.Add("RR_ALLOW_DELETE", typeof(int));
        //        rightsTable.Columns.Add("RR_ALLOW_AUTHORISE", typeof(int));
        //        rightsTable.Columns.Add("RR_ALLOW_PRINT", typeof(int));
        //        rightsTable.Columns.Add("RR_ALLOW_POST", typeof(int));
        //        rightsTable.Columns.Add("RR_ALLOW_ALL", typeof(int));

        //        foreach (var right in rights)
        //        {
        //            rightsTable.Rows.Add(
        //               // right.RR_ID ?? (object)DBNull.Value,
        //                right.UM_ID ?? (object)DBNull.Value,
        //                right.MF_ID ?? (object)DBNull.Value,
        //               BoolToInt(right.TR_ACCESS),
        //BoolToInt(right.TR_ALLOW_ADD),
        //BoolToInt(right.TR_ALLOW_EDIT),
        //BoolToInt(right.TR_ALLOW_DELETE),
        //BoolToInt(right.TR_ALLOW_AUTHORISE),
        //BoolToInt(right.TR_ALLOW_PRINT),
        //BoolToInt(right.TR_ALLOW_POST),
        //BoolToInt(right.TR_ALLOW_ALL)
        //            );
        //        }

        //        cmd.Parameters.AddWithValue("@I_RR_UR_ID", roleId);
        //        cmd.Parameters.AddWithValue("@I_CREATED_BY", createdBy);

        //        cmd.Parameters.Add(new SqlParameter("@Permissions", SqlDbType.Structured)
        //        {
        //            TypeName = "dbo.UserRoleRightsType",
        //            Value = rightsTable
        //        });

        //        await con.OpenAsync();
        //        await cmd.ExecuteNonQueryAsync();
        //    }
    }
}
