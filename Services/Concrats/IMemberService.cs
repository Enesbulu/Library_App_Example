using Entity.Modals;

namespace Services.Concrats
{
    public interface IMemberService
    {
        IEnumerable<Member> GetAllMembers(bool trackChanges);
        Member GetOneMemberById(int id, bool trackChanges);
        Member CreateOneMember(Member member);
        void UpdateOneMember(int id, Member member, bool trackChanges);
        void DeleteOneMember(int id, bool trackChanges);
    }
}
