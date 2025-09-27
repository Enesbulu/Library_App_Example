using Entity.Modals;
using Repositories.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.EFCore
{
    public class MemberRepository : RepositoryBase<Member>, IMemberRepository
    {
        public MemberRepository(RepositoryContext context) : base(context)
        {
        }

        public void CreateOneMember(Member member) => Creat(member);

        public void DeleteOneMember(Member member) => Delete(member);

        public IQueryable<Member> GetAllMembers(bool trackChanges) => FindAll(trackChanges);

        public Member GetOneMemberById(int id, bool trackChanges) => FindByCondition(m => m.Id.Equals(id), trackChanges).FirstOrDefault();

        public void UpdateOneMember(Member member)=> Update(member);
    }
}
