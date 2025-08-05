using MITUserAccounts;

namespace MitLib.Modules.UserAccount.Interfaces
{
    public interface IUserAccountService
    {
        bool SaveChangeMyPassword();

        bool CheckDefaultUser(string username);

        UserManager UserManagers { get; set; }

        string UserName { get; set; }

        string CurrentUserName { get; set; }

        string UserType { get; set; }

        string NewPassword { get; set; }

        string CurrentPassword { get; set; }

        string ConfirmPassword { get; set; }

        bool IsLogoutEnable { get; set; }

        int DurationMinutes { get; set; }

        User.USER_TYPE CurrentUserType { get; set; }

        /// <summary>
        ///  If user account is valid and account level is equal or above engineer level
        /// </summary>
        /// <returns></returns>
        bool IsUserAccountLoginOK(User.USER_TYPE minUserLevel = User.USER_TYPE.USER_ENGINEER);
    }
}