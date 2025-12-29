using SimpleBankReceiptApp.Domain.RoleAssign;

namespace WebAPI.Interface
{
    public interface IUserRoleRightsRepository
    {
        List<UserRoleRightsDTO> GetUserRights(int roleId, int compCode);
         Task SaveUserRoleRightsAsync(int roleId, int createdBy, List<UserRoleRightsTypeDTO> rights);
    }
}
