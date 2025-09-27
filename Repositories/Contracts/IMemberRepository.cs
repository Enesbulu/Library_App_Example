using Entity.Modals;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Contracts
{
    public  interface IMemberRepository: IRepositoryBase<Member>
    {
        IQueryable<Member> GetAllMembers(bool trackChanges);
        Member GetOneMemberById(int id, bool trackChanges);
        void CreateOneMember(Member member);
        void UpdateOneMember(Member member);
        void DeleteOneMember(Member member);
    }
}
