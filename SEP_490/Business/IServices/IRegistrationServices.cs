using Business.DTOs.Registration;
using Business.Page;
using Business.ViewModel;
using Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.IServices
{
    public interface IRegistrationServices
    {
        Task<string> ApproveViewerInformation(VerifyAccountDTO request, UserAccount account);
        Task<string> AddNewRegisterToJoinClub(JoinToClubDTO request, UserAccount account);
        Task<string> ApproveRegisterToClubForm(int regisId, UserAccount account,int groupId);
        Task<string> ApproveAllRegisterToClubForm(UserAccount account,int activityId,int groupId );
        Task<string> RejectegisterToClubForm(int regisId, UserAccount account, int groupId);
        Task<string> RejectAllRegisterToClubForm( UserAccount account, int activityId, int groupId);
        Task<string> ApproveInterview(int regisId, UserAccount account, int groupId);
        Task<string> Rejectnterview(int regisId, UserAccount account, int groupId);
        Task<string> ApproveToBecomeMember(int regisId, int clubAccountId, UserAccount account ,int groupId);
        Task<string> RejectToBecomeMember(int regisId, int clubAccountId, UserAccount account,int groupId);
        Task<string> CreateNewClub(CreateNewClubDTO request, UserAccount account);
        Task<string> ApproveCreateNewClubForm(int regisId, UserAccount account);
        Task<string> RejectCreateNewClubForm(int regisId, UserAccount account);

        Task<PageResult<Registration>> GetAll(string? keyword, Pagination pagination);
       // Task<IEnumerable<Registration>> GetAll();
        Task<IEnumerable<Registration>> GetByType(int TypeId);

        Task<IEnumerable<Registration>> GetByTypeAndStatus(int TypeId,int status);

        

       Task<string> getStatusOfRegister(int regisId,int accountID);

        Task<IEnumerable<RegistrationStatusVM>> getStatusOfAllRegister(int accountId);

        // Lấy tất cả các đơn theo Activity
        Task<PageResult<Registration>> getAllRegistrationInActivity(string? keyword, Pagination pagination, int activity);
    }
}
