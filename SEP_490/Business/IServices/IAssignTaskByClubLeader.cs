using Business.DTOs.ActivityOfClub;
using Business.DTOs.AssignTask;
using Business.Page;
using Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.IServices
{
    public interface IAssignTaskByClubLeader
    {
        Task<string> AssignTaskToGroup(AssignTaskToGroupDTO dto, UserAccount account, int detailId,int groupId);
        Task<string> AssignTaskToMember(AssignTaskToGroupDTO dto, UserAccount account, int detail, int clubAccountId);
        Task<string> UpdateTaskToGroup(AssignTaskToGroupDTO dto, UserAccount account, int detail, int groupId);
        Task<string> Cancel( UserAccount account, int detail);


        Task<PageResult<GroupAction>> getAllTask(string? keyword, Pagination pagination, int detailId);
        Task<PageResult<GroupAction>> getAllTaskByGroup(string? keyword, Pagination pagination,int groupId);
        Task<PageResult<GroupAction>> getAllTaskByIdByGroup(string? keyword, Pagination pagination, int groupId,int actionId);




        
       


    }
}
